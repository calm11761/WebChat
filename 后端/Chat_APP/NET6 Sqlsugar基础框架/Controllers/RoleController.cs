using Basis__Common;
using Basis_IService;
using Basis_Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NET6_Sqlsugar基础框架.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RoleController : BaseController<IRoleService>
    {
        public RoleController(IRoleService _service) : base(_service)
        {
        }

        [HttpPost]
        public WebResponseContent GetRole()
        {
            return Service.GetRole();
        }

        [HttpPost]
        public WebResponseContent AddRole([FromBody] Dt_Role role)
        {
            return Service.AddRole(role);
        }

        [HttpPost]
        public WebResponseContent DelRole(int[] ids)
        {
            return Service.DelRole(ids);
        }

        [HttpPost]
        public WebResponseContent UpRole([FromBody]Dt_Role role)
        {
            return Service.UpRole(role);
        }
    }
}
