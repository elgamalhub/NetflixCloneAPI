using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs
{
    public class TrendingContentsDto
    {
        public Guid ContentId { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string TypeEn { get; set; } = string.Empty;
        public string TypeAr { get; set; } = string.Empty;
        public int AgeRating { get; set; }
        public List<string> CategoriesEn { get; set; } = new();
        public List<string> CategoriesAr { get; set; } = new();

        // New properties
        public List<EmotionSummaryDto> Emotions { get; set; } = new();
        public UserReactionSummaryDto? UserReaction { get; set; }
        public bool IsInMyList { get; set; }

        //episode count for series content
        public int EpisodeCount { get; set; }
        public List<EpisodeDto> Episodes { get; set; } = new();

    }
}
