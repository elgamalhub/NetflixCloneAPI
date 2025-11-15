using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    public class GetMostWatchedContentQueryHandler : IRequestHandler<GetMostWatchedContentQuery, IEnumerable<MostWatchedContentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetMostWatchedContentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MostWatchedContentDto>> Handle(GetMostWatchedContentQuery request, CancellationToken cancellationToken)
        {
            // 1️⃣ Fetch all content views
            var allViews = await _unitOfWork.ContentViewRepository.GetAllAsync(cancellationToken);

            // 2️⃣ Filter by last X days if specified
            if (request.LastDays.HasValue)
            {
                var cutoff = DateTime.UtcNow.AddDays(-request.LastDays.Value);
                allViews = allViews.Where(v => v.WatchedAt >= cutoff).ToList();
            }

            // 3️⃣ Group by ContentId and count views
            var grouped = allViews
                .GroupBy(v => v.ContentId)
                .Select(g => new
                {
                    ContentId = g.Key,
                    ViewCount = g.Count()
                })
                .OrderByDescending(x => x.ViewCount)
                .Take(request.Top)
                .ToList();

            // 4️⃣ Fetch content info
            var contentIds = grouped.Select(g => g.ContentId).ToList();
            var contents = await _unitOfWork.ContentRepository.FindAsync(c => contentIds.Contains(c.Id), cancellationToken);

            // 5️⃣ Map to DTOs
            var dtos = grouped.Select(g =>
            {
                var content = contents.FirstOrDefault(c => c.Id == g.ContentId);
                if (content == null) return null;

                return new MostWatchedContentDto
                {
                    ContentId = content.Id,
                    TitleEn = content.TitleEn,
                    TitleAr = content.TitleAr,
                    ThumbnailUrl = content.ThumbnailUrl,
                    BannerUrl = content.BannerUrl,
                    ViewCount = g.ViewCount
                };
            })
            .Where(x => x != null)
            .ToList()!;

            return dtos;
        }
    }
}
