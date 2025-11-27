using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class ContentDashboardReportDTO
    {
        public int TotalContent { get; set; }
        public int KidsContent { get; set; }      // AgeRating <= 12
        public int AdultContent { get; set; }     // AgeRating > 12
        public int MoviesCount { get; set; }      // Episodes = 0
        public int SeriesCount { get; set; }      // Episodes > 0
    }

}
