using Basis__Common;
using Basis_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_IService.ChatIService
{
    public interface IFriendshipService
    {
        /// <summary>
        /// 交友
        /// </summary>
        /// <param name="Friendship"></param>
        /// <returns></returns>
        WebResponseContent DatingFriends(Dt_Friendship Friendship);

        /// <summary>
        /// 删除好友
        /// </summary>
        /// <param name="friendship">好友id</param>
        /// <returns></returns>
        WebResponseContent DeleteFriends(int userid, int friendid);

        /// <summary>
        /// 显示好友列表
        /// </summary>
        /// <returns></returns>
        WebResponseContent FriendsList(int userid);
    }
}
