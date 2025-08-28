using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WIDESEAWCS_DTO.Telescopic
{
    public class PaginationDTO
    {
        /// <summary>
        /// 第几页
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 一页多少个数据
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 模糊查询的字段
        /// </summary>
        public string? searchKeyword { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime ?startDate { get; set; }


        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? endDate { get; set; }


        /// <summary>
        /// 排序字段名
        /// </summary>
        public string ?sortField { get; set; }   

        /// <summary>
        /// 排序方式："asc" 或 "desc"
        /// </summary>
        public string ?sortOrder { get; set; }

    }
}
