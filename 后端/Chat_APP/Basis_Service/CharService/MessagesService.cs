using Basis__Common;
using Basis_DTO;
using Basis_IService.ChatIService;
using Basis_Model.Models;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_Service.CharService
{
    public class MessagesService : BaseService, IMessagesService
    {


        // 通过构造函数注入 IRepository
        public MessagesService(ISqlSugarClient db) : base(db)
        {

        }


        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="messageDTO"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> SaveMessageAsync(MessageDTO messageDTO)
        {
            try
            {
              
                // 判断是私聊还是群聊：toUserId 为R开头就是群聊填的是 RoomId；否则是私聊
                var isGroup = messageDTO.toUserID.StartsWith("R"); //通过检查toUserId是否以"R"开头来判断是群聊还是私聊

                var newMessage = new Dt_Messages
                {
                    SenderId = messageDTO.fromUserID,
                    Content = messageDTO.message,
                    MessageType = "text", // 如果前端以后要发图片或文件可以扩展
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                if (isGroup)
                {
                    // 群聊，toUserID是 "R123"，要去掉R再转int
                    //newMessage.RoomId = messageDTO.toUserID.Substring(1);
                    newMessage.RoomId = messageDTO.toUserID;
                    newMessage.ReceiverId = null; // 群聊没有特定接收者
                }
                else
                {
                    newMessage.ReceiverId = int.Parse(messageDTO.toUserID);
                    newMessage.RoomId = null;
                }

                // 插入数据库
                await Db.Insertable(newMessage).ExecuteCommandAsync();
                return new WebResponseContent { Status = true, Data = newMessage };
            }
            catch (Exception ex)
            {
                return new WebResponseContent
                {
                    Status = false,
                    Message = "消息保存失败",
                    Data = ex.Message 
                };
                }
        }



        /// <summary>
        /// 接收某个用户的信息
        /// </summary>
        /// <param name="userid">好友id（发送消息者）</param>
        /// <param name="receiveid">用户id（接收信息者）</param>
        /// <returns></returns>
        public async Task<WebResponseContent> ReceiveInformation(int userid, int receiveid)
        {
            try
            {
                var result = await Db.Queryable<Dt_Messages>()
            .Where(x => (x.SenderId == userid && x.ReceiverId == receiveid)||(x.SenderId == receiveid  && x.ReceiverId == userid))
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(); // 注意这里用 ToListAsync()
                return  new WebResponseContent { Status = true, Data = result };
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
            
        }






        /// <summary>
        /// 接收群聊消息
        /// </summary>
        /// <param name="roomid"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> ReceiverGroup(string  roomid)
        {
            try
            {
                //这种本质还是INNER JOIN连接，只是语法糖封装了
                //var result =await Db.Queryable<Dt_Messages>().Where(x => x.RoomId == roomid).OrderBy(x => x.CreatedAt).ToListAsync();
                var result =await Db.Queryable<Dt_Messages,Dt_User>((a,b)=>a.SenderId==b.Id && a.RoomId == roomid)
                    .Select((a, b) => new
                    {
                        b.Id,
                        b.TrueName,
                        b.Name,
                        a.Content,
                        a.CreatedAt  // 建议加上时间字段用于排序
                    })
                    .OrderBy(a => a.CreatedAt)  // 按时间排序
                    .ToListAsync();
                return new WebResponseContent { Status = true, Data = result };
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }


    }
}
