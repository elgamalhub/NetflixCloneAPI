using System;
using System.Collections.Generic;

namespace Portal.Application.DTOs.Content
{
    public class ContentDto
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

        public string TypeEn { get; set; } = string.Empty;
        public string TypeAr { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public int AgeRating { get; set; }

        public List<string> CategoriesEn { get; set; } = new();
        public List<string> CategoriesAr { get; set; } = new();

        public List<EpisodeDto> Episodes { get; set; } = new();
        public List<ContentLanguageDto> Languages { get; set; } = new();
    }

    public class EpisodeDto
    {
        public Guid Id { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public int EpisodeNumber { get; set; }
        public string? VideoUrl { get; set; }
        public int SeasonNumber { get; set; }
    }
}
