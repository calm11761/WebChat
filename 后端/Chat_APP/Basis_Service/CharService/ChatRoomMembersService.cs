using Basis__Common;
using Basis_IService;
using Basis_IService.ChatIService;
using Basis_Model.Models;
using SqlSugar;

namespace Basis_Service.CharService
{
    public class ChatRoomMembersService : BaseService, IChatRoomMembersService
    {
        private readonly IUserService _userService;
        public ChatRoomMembersService(ISqlSugarClient db, IUserService userService) : base(db)
        {
            _userService = userService;
        }

        public WebResponseContent CreateRoom(string roomname, int OwnerId )
        {
            try
            {
               
                //获取今天的日期
                string today = $"R{DateTime.Now:yyyyMMdd}";
                //查询数据库，找到当天最大的RoomId
                var maxrommid = Db.Queryable<Dt_ChatRoomMembers>().Where(x => x.RoomId.StartsWith(today)).OrderByDescending(x => x.RoomId).First();

                //默认编号
                int nextNumber = 1;

                if (maxrommid != null)
                {
                    //获取最后俩分钟编号
                    string lasttime = maxrommid.RoomId.Substring(6, 2);
                    if (int.TryParse(lasttime,out int lastNumber))
                    {
                        nextNumber = lastNumber+1;
                    }
                }

                //生成 roomid
              var Customizeid = $"{today}{nextNumber:D3}";//d3表示 3位，不足补0

                var room = new Dt_ChatRoomMembers()
                {
                    RoomId = Customizeid,
                    Name = roomname,
                    OwnerId = OwnerId,//群主用户ID
                };
                Db.Insertable(room).ExecuteCommand();
                return new WebResponseContent { Status=true, Data = room };


            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }

        
        /// <summary>
        /// 加入房间
        /// </summary>
        /// <param name="rooid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public WebResponseContent joinRoom(string rooid,int userid)
        {
            try
            {
                //先查找是否存在该群
                var exsit = Db.Queryable<Dt_ChatRoomMembers>().Where(x => x.RoomId == rooid).First();
                if (exsit==null)
                {
                    return new WebResponseContent { Status = false, Message = "没有找到该群，请检查id是否存在" };
                };
                if (exsit.OwnerId==userid||exsit.UserId==userid)
                {
                    return new WebResponseContent { Status = false, Message = "你已经加入了该群了，请勿重复添加" };
                }
                var user = new Dt_ChatRoomMembers()
                {
                    RoomId = exsit.RoomId,
                    Name = exsit.Name,
                    OwnerId = exsit.OwnerId,
                    CreatedAt = exsit.CreatedAt,
                    UserId = userid,
                    JoinedAt = DateTime.Now,
                };
                Db.Insertable(user).ExecuteCommand();
                return new WebResponseContent { Status=true,Data = user };
                
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message  };
            }
        }


        /// <summary>
        /// 退出房间
        /// </summary>
        /// <param name="userid">要退出的用户</param>
        /// <param name="roomid">退出的房间</param>
        /// <returns></returns>
        public WebResponseContent releaseRoom(int userid,string roomid)
        {
            try
            {
                var release = Db.Queryable<Dt_ChatRoomMembers>().Where(x => x.UserId == userid && x.RoomId == roomid).First();
                if (release == null)
                {
                    return new WebResponseContent { Status = false, Message = "你没有加入该房间" };
                }
                var reslut=Db.Deleteable(release).ExecuteCommand(); ;
                return new WebResponseContent { Status=true, Data = reslut ,Message="退出成功"};

            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status=false, Message = ex.Message };
            }
        }


        /// <summary>
        /// 查看自己创建的群聊列表
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public WebResponseContent selfGroup(int userid)
        {
            try
            {
                var query = Db.Queryable<Dt_ChatRoomMembers>()
                .Where(x => x.OwnerId == userid)
                .InnerJoin<Dt_User>((room, user) => room.OwnerId == user.Id)
                .Select((room, user) => new
                {
                    user.Id,
                    user.TrueName,
                    room.RoomId,
                    room.Name,
                    room.CreatedAt
                })
                .ToList();
                return new WebResponseContent { Status = true, Data = query };

            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }


        /// <summary>
        /// 查看这个群的用户有那些
        /// </summary>
        /// <returns></returns>
        public WebResponseContent GroupChatList(string roomid)
        {
            try
            {
                var query = Db.Queryable<Dt_ChatRoomMembers>().Where(x => x.RoomId == roomid)
                     .InnerJoin<Dt_User>((a, b) => a.UserId==b.Id).Select((a,b)=>new
                     {
                        b.Id,
                        b.TrueName,
                        b.Account,
                        b.AvatarUrl,
                        a.Name,
                        a.RoomId,
                     }).ToList(); 
                return new WebResponseContent { Status = true, Data = query };

            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 该用户加入的群聊
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        public WebResponseContent Joinedgroupchat(int userid)
        {
            try
            {
               var reslut=Db.Queryable<Dt_ChatRoomMembers>().Where(x=>x.OwnerId==userid||x.UserId==userid).ToList();
                //按Roomid去重
                var distinctrooms = reslut.GroupBy(x => x.RoomId) //按roomid分组
                 .Select(x => x.First())//取每个Roomid的第一条记录
                 .ToList();
                return new WebResponseContent { Status = true, Data = distinctrooms };

            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 展示全部房间
        /// </summary>
        /// <returns></returns>
        public WebResponseContent GetAllRooms()
        {
            try
            {
                var reslut = Db.Queryable<Dt_ChatRoomMembers>().Where(x => x.UserId == 0)
                    .InnerJoin<Dt_User>((a, b) => a.OwnerId == b.Id)
                    .Select((a, b) => new {
                        a.Id,
                        a.RoomId,
                        a.Name,
                        b.TrueName,
                        a.CreatedAt,
                    }).ToList();

                return new WebResponseContent { Status = true,Data = reslut };
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }
    }
}
