using MediatR;
using Portal.Application.DTOs.Content;

namespace Portal.Application.Queries.Content;

public class GetFilteredContentQuery : IRequest<GetFilteredContentResult>
{
    public Guid? ProfileId { get; init; }
    public Guid? ContentTypeId { get; init; }
    public List<Guid>? CategoryIds { get; init; }
    public int? ReleaseYear { get; init; }
    public string? SortBy { get; init; } // "title_asc", "title_desc", "a-z", "z-a", "release_date_asc", "release_date_desc", "newest", "oldest"
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public Guid? LanguageId { get; init; }
    public string? LanguageType { get; init; } // Original / Dubbed / Subtitled

    public List<string>? RestrictedKeywords { get; set; }
    public bool UseProfileRestrictions { get; set; } = true;
    public string? AvailabilityFilter { get; set; } = "available";

}

public record GetFilteredContentResult(
    List<ContentBasedProfileDto> Contents,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);