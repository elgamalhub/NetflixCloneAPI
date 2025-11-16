using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs
{
    public class ContentReactionStatsDto
    {
        public Guid ContentId { get; set; }
        public int Likes { get; set; }
        public int Dislikes { get; set; }
        public int Loves { get; set; }
    }
}
