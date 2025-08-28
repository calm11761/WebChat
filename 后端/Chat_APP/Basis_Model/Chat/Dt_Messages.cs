using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_Model.Models
{
    [SugarTable("Dt_Messages","信息表")]
    public class Dt_Messages
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "消息ID")]
        public int Id { get; set; }

        [SugarColumn(ColumnDescription = "发送者用户ID")]
        public int SenderId { get; set; }

        [SugarColumn(IsNullable = true, ColumnDescription = "接收者用户ID（私聊）")]
        public int? ReceiverId { get; set; }

        [SugarColumn(IsNullable = true, ColumnDescription = "群聊ID（群聊）")]
        public string ? RoomId { get; set; }

        [SugarColumn(ColumnDataType = "nvarchar(max)", ColumnDescription = "消息内容")]
        public string Content { get; set; }

        [SugarColumn(Length = 20, ColumnDescription = "消息类型（text/image等）")]
        public string MessageType { get; set; } = "text";

        [SugarColumn(ColumnDescription = "是否已读")]
        public bool IsRead { get; set; } = false;

        [SugarColumn(ColumnDescription = "发送时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
