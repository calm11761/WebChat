using Basis__Common;
using Basis_IService;
using Basis_IService.ChatIService;
using Basis_Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NET6_Sqlsugar基础框架.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ChatRoomMembersController : BaseController<IChatRoomMembersService>
    {
        public ChatRoomMembersController(IChatRoomMembersService chatRoomMembersService) : base(chatRoomMembersService)
        {

        }

        /// <summary>
        /// 创建房间
        /// </summary>
        /// <param name="roomname"></param>
        /// <param name="OwnerId"></param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent CreateRoom(string roomname, int OwnerId)
        {
            return Service.CreateRoom(roomname, OwnerId);
        }


        /// <summary>
        /// 加入房间
        /// </summary>
        /// <param name="rooid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent joinRoom(string rooid, int userid)
        {
            return Service.joinRoom(rooid, userid);
        }


        /// <summary>
        /// 退出房间
        /// </summary>
        /// <param name="userid">要退出的用户</param>
        /// <param name="roomid">退出的房间</param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent releaseRoom(int userid, string roomid)
        {
           // var clientIP = HttpContext.GetClientIP();
            return Service.releaseRoom(userid,roomid);
        }


        /// <summary>
        ///查看自己创建的群聊列表
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent selfGroup(int userid)
        {
            return Service.selfGroup(userid);
        }


        /// <summary>
        /// 查看这个群的用户有那些
        /// </summary>
        /// <param name="roomid"></param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent GroupChatList(string roomid)
        {
            return Service.GroupChatList(roomid);
        }


        /// <summary>
        ///该用户加入的群聊
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent Joinedgroupchat(int userid)
        {
            return Service.Joinedgroupchat(userid);
        }

        /// <summary>
        /// 展示全部房间
        /// </summary>
        /// <returns></returns>
        [HttpPost, Authorize]
        public WebResponseContent GetAllRooms()
        {
            return Service.GetAllRooms();
        }





    }
}
