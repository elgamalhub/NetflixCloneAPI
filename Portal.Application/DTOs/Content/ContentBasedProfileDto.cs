using Portal.Application.Queries.CategoriesQueries;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Content
{
    public class ContentBasedProfileDto
    {
        public Guid Id { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;
        public string BannerUrl { get; set; } = string.Empty;

        public int? Duration { get; set; }           // for movies
        public string? VideoUrl { get; set; }        // for movies

        public Guid ContentTypeId { get; set; }
        public string ContentTypeNameEn { get; set; }
        public string ContentTypeNameAr { get; set; }

        public DateTime ReleaseDate { get; set; }
        public int AgeRating { get; set; }
        public List<CategoryDto> Categories { get; set; }
        public int EpisodeCount { get; set; }
    }
}
