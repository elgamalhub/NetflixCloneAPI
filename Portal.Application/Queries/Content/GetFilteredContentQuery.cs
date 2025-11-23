using MediatR;
using Portal.Application.DTOs.Content;

namespace Portal.Application.Queries.Content;

public class GetFilteredContentQuery : IRequest<GetFilteredContentResult>
{
    public Guid? ProfileId { get; init; }
    public Guid? ContentTypeId { get; init; }
    public List<Guid>? CategoryIds { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public record GetFilteredContentResult(
    List<ContentBasedProfileDto> Contents,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);