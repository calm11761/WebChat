using Microsoft.AspNetCore.SignalR;
using Basis_IService.ChatIService;
using Basis_DTO;
using System.Threading.Tasks;

public class ChatHub : Hub
{
    private readonly IMessagesService _messagesService;
    private readonly IChatRoomMembersService _chatRoomMembersService;

    public ChatHub(IMessagesService messagesService, IChatRoomMembersService chatRoomMembersService)
    {
        _messagesService = messagesService;
        _chatRoomMembersService = chatRoomMembersService;
    }

    // 私聊发送
    public async Task SendPrivateMessage(int fromUserId, string toUserId, string message)
    {
        var saveResult = await _messagesService.SaveMessageAsync(new MessageDTO
        {
            fromUserID = fromUserId,
            toUserID = toUserId,
            message = message
        });

        if (saveResult.Status)
        {
            await Clients.User(toUserId).SendAsync("ReceivePrivateMessage", fromUserId, message);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", "消息保存失败：" + saveResult.Message);
        }
    }

    // 群聊发送
    public async Task SendGroupMessage(string roomId, int fromUserId, string message)
    {
        var saveResult = await _messagesService.SaveMessageAsync(new MessageDTO
        {
            fromUserID = fromUserId,
            toUserID = roomId, // 群聊 roomId 形如 "R123"
            message = message
        });

        if (saveResult.Status)
        {
            await Clients.Group(roomId).SendAsync("ReceiveGroupMessage", fromUserId, message);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", "群聊消息保存失败：" + saveResult.Message);
        }
    }

    // 新连接加入 SignalR（用于私聊）
    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext().Request.Query["userId"];
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId); // 便于私聊分组
        }
        await base.OnConnectedAsync();
    }

    // 加入群组
    public async Task JoinGroup(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
    }
}
