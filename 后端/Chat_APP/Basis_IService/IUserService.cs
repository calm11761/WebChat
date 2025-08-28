using Basis__Common;
using Basis_DTO;
using Basis_Model.Models;
using Microsoft.AspNetCore.Mvc;
using WIDESEAWCS_DTO.Telescopic;

namespace Basis_IService
{
    public interface IUserService
    {
        WebResponseContent AddUser(Dt_User user);

        /// <summary>
        /// 登入
        /// </summary>
        /// <param name="loginDto"></param>
        /// <returns></returns>
        Task<WebResponseContent> Login(LoginDto loginDto);


        /// <summary>
        /// 生成验证码图片字节流
        /// </summary>
        /// <param name="codeLength">验证码长度</param>
        /// <returns>字节数组和验证码字符串</returns>
        (byte[] ImageBytes, string Code) GenerateCaptchaImage(int codeLength = 4);

        WebResponseContent PageData(PaginationDTO paginationDTO);

        //删除用户
        WebResponseContent DelUserData(int id);

        //编辑用户
        WebResponseContent UpUserData(Dt_User user);

        //批量删除
        WebResponseContent DelUserLIst(int[] keys);
        

    }
}
