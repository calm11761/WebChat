using Basis__Common;
using Basis_IService;
using Basis_IService.ChatIService;
using Basis_Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NET6_Sqlsugar基础框架.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FriendshipController : BaseController<IFriendshipService>
    {
        public FriendshipController(IFriendshipService friendshipService) : base(friendshipService)
        {

        }

        [HttpPost]
        public WebResponseContent DatingFriends([FromBody]Dt_Friendship Friendship) 
        { 
                return Service.DatingFriends(Friendship);
        }


        [HttpPost]
        public WebResponseContent DeleteFriends(int userid,int friendid)
        {
            return Service.DeleteFriends(userid,friendid);
        }


        [HttpPost]
        public WebResponseContent FriendsList(int userid)
        {
            return Service.FriendsList(userid);
        }




    }
}
