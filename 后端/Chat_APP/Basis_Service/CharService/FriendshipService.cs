using Basis__Common;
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
    public class FriendshipService : BaseService, IFriendshipService
    {
        public FriendshipService(ISqlSugarClient db) : base(db)
        {
        }


        /// <summary>
        /// 交友
        /// </summary>
        /// <param name="Friendship"></param>
        /// <returns></returns>
        public WebResponseContent DatingFriends(Dt_Friendship Friendship)
        {
            try
            {
                var user = Db.Queryable<Dt_User>().Where(x => x.Id == Friendship.FriendId).First();
                if (user==null)
                {
                    return new WebResponseContent { Status = false, Message = "请确认id是否正确，添加失败" };
                }

                // 判断是否已经是好友（双向判断）
                var exsit = Db.Queryable<Dt_Friendship>()
                    .Where(x =>
                        (x.UserId == Friendship.UserId && x.FriendId == Friendship.FriendId) ||
                        (x.UserId == Friendship.FriendId && x.FriendId == Friendship.UserId))
                    .First();

                if (exsit != null)
                {
                    return new WebResponseContent { Status = false, Message = "你们已经是好友了" };
                }

                Friendship.CreatedAt = DateTime.Now;
                var result = Db.Insertable(Friendship).ExecuteReturnEntity();

                return new WebResponseContent { Status = true, Message = "添加好友成功", Data = result };
            }
            catch (Exception ex)
            {
                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }


        public WebResponseContent DeleteFriends(int userid, int friendid)
        {
            try
            {
                // 查询两条记录：userid -> friendid 和 friendid -> userid
                var friends = Db.Queryable<Dt_Friendship>()
                    .Where(x =>
                        (x.FriendId == friendid && x.UserId == userid) ||
                        (x.FriendId == userid && x.UserId == friendid))
                    .ToList();

                if (friends == null || friends.Count == 0)
                {
                    return new WebResponseContent { Status = false, Message = "删除失败，没有找到该用户" };
                }


                // 一次性删除这两条
                var result = Db.Deleteable(friends).ExecuteCommand();


                return new WebResponseContent { Status = true, Message = "删除成功", Data = result };
            }
            catch (Exception ex)
            {
                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }



        /// <summary>
        /// 查看好友
        /// </summary>
        /// <returns></returns>
        public WebResponseContent FriendsList(int userid)
        {
            try
            {
                var user = Db.Queryable<Dt_User>().Where(x=>x.Id==userid).First();
                if (user==null)
                {
                    return new WebResponseContent { Status = false, Message = "未找到该用户" };
                }
                var result = Db.Queryable<Dt_User, Dt_Friendship>((a, b) =>
                 (a.Id == b.FriendId && b.UserId == userid) ||
                 (a.Id == b.UserId && b.FriendId == userid))
             .Select((a, b) => new
             {
                 a.Id,
                 a.Account,
                 a.Name,
                 a.TrueName,
                 a.AvatarUrl,
                 a.LastActiveAt,
                 b.CreatedAt
             })
             .Where(a => a.Id != userid) //去掉当前用户自己,这样就只会显示一条而不是俩条
             .Distinct()  // 关键：去重
             .ToList(); // 同步执行查询
                if (result==null)
                {
                    return new WebResponseContent { Status = false,Message="你暂时还未添加好友" };
                }
                return new WebResponseContent { Status = true, Data = result };

            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status = false, Message = ex.Message };
            }
        }
    }
}
