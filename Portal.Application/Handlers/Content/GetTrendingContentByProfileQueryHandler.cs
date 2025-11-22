using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Content;

public class GetTrendingContentByProfileQueryHandler
    : IRequestHandler<GetTrendingContentByProfileQuery, IEnumerable<TrendingContentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private const int KidMaxAgeRating = 13;

    public GetTrendingContentByProfileQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TrendingContentDto>> Handle(
        GetTrendingContentByProfileQuery request,
        CancellationToken cancellationToken)
    {
        // 1) Fetch content views (filter by lastDays if provided)
        var allViews = await _unitOfWork.ContentViewRepository.GetAllAsync(cancellationToken);
        if (request.LastDays.HasValue)
        {
            var cutoff = DateTime.UtcNow.AddDays(-request.LastDays.Value);
            allViews = allViews.Where(v => v.WatchedAt >= cutoff).ToList();
        }

        // 2) Check if profile is Kid type
        bool isKidProfile = false;
        if (request.ProfileId.HasValue)
        {
            var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId.Value, cancellationToken);
            if (profile != null)
            {
                var profileType = await _unitOfWork.ProfileTypeRepository.GetByIdAsync(profile.ProfileTypeId, cancellationToken);
                isKidProfile = profileType?.Name == "Kid";
            }
        }

        // 3) Group and get view counts
        var viewCounts = allViews
            .GroupBy(v => v.ContentId)
            .Select(g => new { ContentId = g.Key, ViewCount = g.Count() })
            .ToDictionary(x => x.ContentId, x => x.ViewCount);

        if (!viewCounts.Any())
            return Enumerable.Empty<TrendingContentDto>();

        // 4) Load all content for these ids
        var contentIds = viewCounts.Keys.ToList();
        var contents = (await _unitOfWork.ContentRepository
                .FindAsync(c => contentIds.Contains(c.Id), cancellationToken))
            .ToList();

        // 5) Apply Kid profile filter if needed
        if (isKidProfile)
        {
            contents = contents.Where(c => c.AgeRating <= KidMaxAgeRating).ToList();
        }

        // 6) Sort by view count and take top N
        var topContents = contents
            .OrderByDescending(c => viewCounts.GetValueOrDefault(c.Id, 0))
            .Take(request.Top)
            .ToList();

        if (!topContents.Any())
            return Enumerable.Empty<TrendingContentDto>();

        var topContentIds = topContents.Select(c => c.Id).ToList();

        // 7) Load ContentCategory rows for these contentIds
        var contentCategoryRows = (await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => topContentIds.Contains(cc.ContentId), cancellationToken))
            .ToList();

        var contentIdToCategoryIds = contentCategoryRows
            .GroupBy(cc => cc.ContentId)
            .ToDictionary(g => g.Key, g => g.Select(cc => cc.CategoryId).ToList());

        // 8) Load categories
        var allCategoryIds = contentCategoryRows.Select(cc => cc.CategoryId).Distinct().ToList();
        var categories = (await _unitOfWork.CategoryRepository
                .FindAsync(cat => allCategoryIds.Contains(cat.Id), cancellationToken))
            .ToList();

        // 9) Load content types
        var allTypeIds = topContents.Select(c => c.ContentTypeId).Distinct().ToList();
        var contentTypes = (await _unitOfWork.ContentTypeRepository
                .FindAsync(t => allTypeIds.Contains(t.Id), cancellationToken))
            .ToList();

        // 10) Build DTOs
        var dtos = new List<TrendingContentDto>();
        foreach (var content in topContents)
        {
            var catIdsForContent = contentIdToCategoryIds.GetValueOrDefault(content.Id, new List<Guid>());
            var catsForThisContent = categories.Where(cat => catIdsForContent.Contains(cat.Id)).ToList();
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