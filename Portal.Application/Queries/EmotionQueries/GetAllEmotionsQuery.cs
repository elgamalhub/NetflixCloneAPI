using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.EmotionQueries
{
    public record GetAllEmotionsQuery : IRequest<List<EmotionDto>>;

    public record EmotionDto
    {
        public Guid Id { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string Icon { get; init; } = string.Empty;
        public int DisplayOrder { get; init; }
    }
}
