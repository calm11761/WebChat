using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_DTO
{
    public class FirendMessageDTO
    {
        /// <summary>
        /// 发送者id
        /// </summary>
        public  int   sendUserID { get; set; }

        /// <summary>
        /// 接收者id/私聊或群聊
        /// </summary>
        public int   receiveID { get; set; }


        /// <summary>
        /// 信息
        /// </summary>
        public string message  { get; set; }
    }
}
