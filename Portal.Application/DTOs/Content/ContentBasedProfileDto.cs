using Portal.Application.Queries.CategoriesQueries;

namespace Portal.Application.DTOs.Content;

public class ContentBasedProfileDto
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
    public Guid ContentTypeId { get; set; }
    public string ContentTypeNameEn { get; set; } = string.Empty;
    public string ContentTypeNameAr { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public int AgeRating { get; set; }
    public List<CategoryDto> Categories { get; set; } = new();
    public int EpisodeCount { get; set; }
    public List<EpisodeDto> Episodes { get; set; } = new();

    // New properties
    public List<EmotionSummaryDto> Emotions { get; set; } = new();
    public UserReactionSummaryDto? UserReaction { get; set; }
    public bool IsInMyList { get; set; }
    public List<ContentLanguageDto> Languages { get; set; } = new();

    public bool IsUpcoming { get; set; } // Is ReleaseDate in the future?
    public int? DaysUntilRelease { get; set; } // Days until ReleaseDate

}

public class ContentLanguageDto
{
    public Guid LanguageId { get; set; }
    public string LanguageNameEn { get; set; } = string.Empty;
    public string LanguageNameAr { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Original / Dubbed / Subtitled
}

public class EmotionSummaryDto
{
    public Guid EmotionId { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Count { get; set; }
    public int DisplayOrder { get; set; }

}

public class UserReactionSummaryDto
{
    public Guid EmotionId { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public DateTime ReactedAt { get; set; }
}