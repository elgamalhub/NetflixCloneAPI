using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class ContentWithViewsSummaryDTO
    {
        public Guid ContentId { get; set; }
        public string TitleEn { get; set; }
        public string TitleAr { get; set; }
        public string ThumbnailUrl { get; set; }

        public int ViewsCount { get; set; }
        public int TotalWatchDurationSeconds { get; set; }
        public DateTime? LastWatchedAt { get; set; }
        public int CompletedCount { get; set; }
    }

}
