using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class PagedResultContent<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        // ✅ جديد: نحسب عدد الصفحات تلقائي
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

}
