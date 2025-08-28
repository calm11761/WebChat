using Basis__Common;
using Basis_DTO;
using Basis_Model.Models;
using Microsoft.AspNetCore.Mvc;
using WIDESEAWCS_DTO.Telescopic;

namespace Basis_IService
{
    public interface IRoleService
    {

        WebResponseContent GetRole();

        WebResponseContent AddRole(Dt_Role role);

        WebResponseContent DelRole(int[] ids);
        WebResponseContent UpRole(Dt_Role role);

    }
}
