using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basis_Model.Models
{
    [SugarTable("Dt_UserConnections","在线连接表")]
    public class Dt_UserConnections
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnDescription = "连接ID")]
        public int Id { get; set; }

        [SugarColumn(ColumnDescription = "用户ID")]
        public int UserId { get; set; }

        [SugarColumn(Length = 100, ColumnDescription = "连接ID（SignalR/WebSocket）")]
        public string ConnectionId { get; set; }

        [SugarColumn(ColumnDescription = "连接时间")]
        public DateTime ConnectedAt { get; set; } = DateTime.Now;

        [SugarColumn(ColumnDescription = "最后心跳时间")]
        public DateTime? LastHeartbeatAt { get; set; }
    }

}
