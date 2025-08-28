using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_Model.Models
{ 
    [SugarTable("Dt_Friendship", "好友表")]
    public class Dt_Friendship
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "ID")]
        public int Id { get; set; }

        [SugarColumn(IsNullable =true,ColumnDescription = "用户ID")]
        public int UserId { get; set; }

        [SugarColumn(IsNullable = true, ColumnDescription = "好友用户ID")]
        public int FriendId { get; set; }

        [SugarColumn(IsNullable = true, ColumnDescription = "建立好友时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [SugarColumn(IsNullable = true, Length = 100, ColumnDescription = "备注名称")]
        public string Remark { get; set; }
    }

}
