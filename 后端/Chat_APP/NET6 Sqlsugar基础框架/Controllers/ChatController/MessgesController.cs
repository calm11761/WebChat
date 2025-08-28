using Basis__Common;
using Basis_DTO;
using Basis_IService;
using Basis_IService.ChatIService;
using Basis_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NET6_Sqlsugar基础框架.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MessgesController : BaseController<IMessagesService>
    {
        public MessgesController(IMessagesService messagesService) : base(messagesService)
        {

        }


        /// <summary>
        /// 发送信息/群聊或者/私聊
        /// </summary>
        /// <param name="fromUserId">发送者id</param>
        /// <param name="toUserId">接送者id</param>
        /// <param name="message">发送信息</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WebResponseContent> SaveMessageAsync([FromBody]MessageDTO messageDTO)
        {
            return await Service.SaveMessageAsync(messageDTO);
        }



        /// <summary>
        /// 接收某个用户的信息
        /// </summary>
        /// <param name="userid">好友id（发送消息者）</param>
        /// <param name="receiveid">用户id（接收信息者）</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WebResponseContent> ReceiveInformation(int userid, int receiveid)
        {
            return await Service.ReceiveInformation(userid, receiveid);
        }




        /// <summary>
        /// 接收某个用户的信息
        /// </summary>
        /// <param name="userid">用户id</param>
        /// <param name="senduserid">好友id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WebResponseContent> ReceiverGroup(string roomid)
        {
            return await Service.ReceiverGroup(roomid);
        }

    }
}
