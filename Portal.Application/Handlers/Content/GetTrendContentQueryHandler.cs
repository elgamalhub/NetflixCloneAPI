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
    public class GetTrendContentQueryHandler
        : IRequestHandler<GetMostWatchedContentQuery, IEnumerable<TrendingContentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTrendContentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TrendingContentDto>> Handle(
            GetMostWatchedContentQuery request,
            CancellationToken cancellationToken)
        {
            // 1) Fetch content views (filter by lastDays if provided)
            var allViews = await _unitOfWork.ContentViewRepository.GetAllAsync(cancellationToken);
            if (request.LastDays.HasValue)
            {
                var cutoff = DateTime.UtcNow.AddDays(-request.LastDays.Value);
                allViews = allViews.Where(v => v.WatchedAt >= cutoff).ToList();
            }

            // 2) Group and take top N
            var topGrouped = allViews
                .GroupBy(v => v.ContentId)
                .Select(g => new { ContentId = g.Key, ViewCount = g.Count() })
                .OrderByDescending(x => x.ViewCount)
                .Take(request.Top)
                .ToList();

            if (!topGrouped.Any())
                return Enumerable.Empty<TrendingContentDto>();

            var topContentIds = topGrouped.Select(x => x.ContentId).ToList();

            // 3) Load content rows for those ids
            var contents = (await _unitOfWork.ContentRepository
                    .FindAsync(c => topContentIds.Contains(c.Id), cancellationToken))
                .ToList();

            // 4) Load ContentCategory rows for these contentIds (join table)
            var contentCategoryRows = (await _unitOfWork.ContentCategoryRepository
                    .FindAsync(cc => topContentIds.Contains(cc.ContentId), cancellationToken))
                .ToList();

            // build lookup: contentId -> list of categoryIds
            var contentIdToCategoryIds = contentCategoryRows
                .GroupBy(cc => cc.ContentId)
                .ToDictionary(g => g.Key, g => g.Select(cc => cc.CategoryId).ToList());

            // 5) Collect distinct categoryIds we need and load them once
            var allCategoryIds = contentCategoryRows.Select(cc => cc.CategoryId).Distinct().ToList();
            var categories = (await _unitOfWork.CategoryRepository
                    .FindAsync(cat => allCategoryIds.Contains(cat.Id), cancellationToken))
                .ToList();

            // 6) Load content types (to map type names) in one go
            var allTypeIds = contents.Select(c => c.ContentTypeId).Distinct().ToList();
            var contentTypes = (await _unitOfWork.ContentTypeRepository
                    .FindAsync(t => allTypeIds.Contains(t.Id), cancellationToken))
                .ToList();

            // 7) Build DTOs in same order as topGrouped
            var dtos = new List<TrendingContentDto>(topGrouped.Count);
            foreach (var g in topGrouped)
            {
                var content = contents.FirstOrDefault(c => c.Id == g.ContentId);
                if (content == null) continue;

                // categories for this content (from join table)
                var catIdsForContent = contentIdToCategoryIds.ContainsKey(content.Id)
                    ? contentIdToCategoryIds[content.Id]
                    : new List<Guid>();

                var catsForThisContent = categories
                    .Where(cat => catIdsForContent.Contains(cat.Id))
                    .ToList();

                var type = contentTypes.FirstOrDefault(t => t.Id == content.ContentTypeId);

                dtos.Add(new TrendingContentDto
                {
                    ContentId = content.Id,
                    TitleEn = content.TitleEn,
                    TitleAr = content.TitleAr,
                    ImageUrl = content.ThumbnailUrl ?? content.BannerUrl ?? string.Empty,
                    ReleaseDate = content.ReleaseDate,
                    DescriptionEn = content.DescriptionEn,
                    DescriptionAr = content.DescriptionAr,
                    TypeEn = type?.NameEn ?? string.Empty,
                    TypeAr = type?.NameAr ?? string.Empty,
                    AgeRating = content.AgeRating,
                    CategoriesEn = catsForThisContent.Select(x => x.NameEn).ToList(),
                    CategoriesAr = catsForThisContent.Select(x => x.NameAr).ToList()
                });
            }

            return dtos;
        }
    }
}