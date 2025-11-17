using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.ContentReactionsQueryies
{
    public record GetContentReactionsQuery(Guid ContentId) : IRequest<ContentReactionsDto>;

    public record ContentReactionsDto
    {
        public Guid ContentId { get; init; }
        public int TotalReactions { get; init; }
        public List<ReactionCountDto> ReactionCounts { get; init; } = new();
    }
    public record ReactionCountDto
    {
        public Guid EmotionId { get; init; }
        public string EmotionNameEn { get; init; } = string.Empty;
        public string EmotionNameAr { get; init; } = string.Empty;
        public string Icon { get; init; } = string.Empty;
        public int Count { get; init; }
    }
}
