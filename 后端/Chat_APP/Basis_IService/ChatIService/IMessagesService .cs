using Basis__Common;
using Basis_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_IService.ChatIService
{
    public interface IMessagesService
    {

        /// <summary>
        /// 发送信息/群聊或者/私聊
        /// </summary>
        /// <param name="fromUserId">发送者id</param>
        /// <param name="toUserId">接送者id</param>
        /// <param name="message">发送信息</param>
        /// <returns></returns>
        Task<WebResponseContent> SaveMessageAsync(MessageDTO messageDTO);


        /// <summary>
        /// 接收某个用户的信息
        /// </summary>
        /// <param name="userid">好友id（发送消息者）</param>
        /// <param name="receiveid">用户id（接收信息者）</param>
        /// <returns></returns>
        Task<WebResponseContent> ReceiveInformation(int userid, int receiveid);

        /// <summary>
        /// 接收群聊信息
        /// </summary>
        /// <param name="roomid">群聊id</param>
        /// <returns></returns>
        Task<WebResponseContent> ReceiverGroup(string roomid);


    }
}
