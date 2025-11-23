using MediatR;
using Portal.Application.DTOs;
using Portal.Application.DTOs.Content;

namespace Portal.Application.Queries.Content;

public class GetTrendingContentByProfileQuery : IRequest<IEnumerable<TrendingContentsDto>>
{
    public int Top { get; set; } = 10;
    public int? LastDays { get; set; }
    public Guid? ProfileId { get; set; }
}