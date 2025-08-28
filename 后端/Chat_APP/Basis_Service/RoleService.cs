using Basis__Common;
using Basis__Common.AutomaticallyCreateDatabasesAndTables;
using Basis_IService;
using Basis_Model.Models;
using Microsoft.AspNetCore.Http;
using SqlSugar;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using Basis_DTO;
using WIDESEAWCS_DTO.Telescopic;
using Microsoft.Extensions.Logging;



namespace Basis_Service
{
    public class RoleService : BaseService, IRoleService
    {

        public RoleService(ISqlSugarClient db) : base(db)
        {
        }

        public WebResponseContent AddRole(Dt_Role role)
        {
            try
            {
                var reslut=Db.Insertable<Dt_Role>(role).ExecuteCommand();
                if (reslut<0)
                {
                    return new WebResponseContent { Status = false, Message = "添加失败" };
                }
                return new WebResponseContent { Status=true, Data = reslut,Message ="添加成功" };
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status=false,Message=ex.Message};
            }
        }

        public WebResponseContent DelRole(int[] ids)
        {
            try
            {
                var reslut = Db.Deleteable<Dt_Role>().Where(x =>ids.Contains(x.RoleId)).ExecuteCommand();
                if (reslut<0)
                {
                    return new WebResponseContent { Status = false, Message = "删除失败,没有找到该用户" };
                }
                return new WebResponseContent { Status=true,Data = reslut };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public WebResponseContent GetRole()
        {
            try
            {
                var role = Db.Queryable<Dt_Role>().ToList();
                return new WebResponseContent { Status=true,Data = role };
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status=false,Message=ex.Message };
            }
        }

        public WebResponseContent UpRole(Dt_Role role)
        {
            try
            {
                var reslut = Db.Updateable<Dt_Role>(role).ExecuteCommand();
                if (reslut<0)
                {
                    return new WebResponseContent { Status = false, Message = "更新失败" };
                }
                return new WebResponseContent { Status=true, Data = reslut ,Message="更新成功-"};
            }
            catch (Exception ex)
            {

                return new WebResponseContent { Status=false,Message=ex.Message };
            }
        }
    }
}
