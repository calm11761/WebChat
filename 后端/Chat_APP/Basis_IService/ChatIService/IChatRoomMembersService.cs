using Basis__Common;
using Basis_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_IService.ChatIService
{
    public interface IChatRoomMembersService
    {

        /// <summary>
        /// 创建群聊
        /// </summary>
        /// <param name="roomname">房间名</param>
        /// <param name="OwnerId">创建者id</param>
        /// <returns></returns>
        WebResponseContent CreateRoom(string roomname, int OwnerId);



        /// <summary>
        /// 用户加入群
        /// </summary>
        /// <param name="rooid">房间号</param>
        /// <param name="userid">用户id</param>
        /// <returns></returns>
        WebResponseContent joinRoom(string rooid, int userid);


        /// <summary>
        /// 退出房间
        /// </summary>
        /// <param name="userid">要退出的用户</param>
        /// <param name="roomid">退出的房间</param>
        /// <returns></returns>
        WebResponseContent releaseRoom(int userid, string roomid);

        /// <summary>
        ///查看自己创建的群聊
        /// </summary>
        /// <returns></returns>
        WebResponseContent selfGroup(int userid);


        /// <summary>
        /// 群聊列表
        /// </summary>
        /// <returns></returns>
        WebResponseContent GroupChatList(string roomid);

        /// <summary>
        /// 该用户加入的群聊
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        WebResponseContent Joinedgroupchat(int userid);

        /// <summary>
        /// 展示全部房间
        /// </summary>
        /// <returns></returns>
        WebResponseContent GetAllRooms();




    }

}
