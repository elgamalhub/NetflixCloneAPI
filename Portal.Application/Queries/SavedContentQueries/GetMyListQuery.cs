using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.SavedContentQueries
{
    public record GetMyListQuery(Guid ProfileId) : IRequest<List<SavedContentDto>>;
    public record SavedContentDto
    {
        public Guid Id { get; init; }
        public Guid ContentId { get; init; }
        public string TitleEn { get; init; } = string.Empty;
        public string TitleAr { get; init; } = string.Empty;
        public string ThumbnailUrl { get; init; } = string.Empty;
        public string BannerUrl { get; init; } = string.Empty;
        public int DisplayOrder { get; init; }
        public DateTime AddedAt { get; init; }
    }
}
