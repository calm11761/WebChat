using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_Model.Models
{
    [SugarTable("Dt_ChatRooms", "好友表")]
    public class Dt_ChatRooms
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "群聊ID")]
        public int Id { get; set; }

        [SugarColumn(Length = 100, IsNullable = false, ColumnDescription = "群聊名称")]
        public string Name { get; set; }

        [SugarColumn(ColumnDescription = "群主用户ID")]
        public int OwnerId { get; set; }

        [SugarColumn(ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
