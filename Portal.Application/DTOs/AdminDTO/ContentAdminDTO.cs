using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class ContentAdminDTO
    {
        public Guid Id { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string BannerUrl { get; set; } = string.Empty;
        public int? Duration { get; set; }
        public string? VideoUrl { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int AgeRating { get; set; }
        public List<EpisodeDto> Episodes { get; set; } = new();
    }
}
