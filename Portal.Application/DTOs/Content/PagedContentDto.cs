using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Content
{
    public class PagedContentDto
    {
        public IEnumerable<ContentDto> Contents { get; set; } = new List<ContentDto>();
        public int TotalCount { get; set; }
    }
}
