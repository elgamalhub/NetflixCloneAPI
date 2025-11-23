using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.CategoriesQueries;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Content;

public class GetFilteredContentQueryHandler : IRequestHandler<GetFilteredContentQuery, GetFilteredContentResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private const int KidMaxAgeRating = 13;

    public GetFilteredContentQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetFilteredContentResult> Handle(GetFilteredContentQuery request, CancellationToken cancellationToken)
    {
        // Get all content
        var contents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken);
        var contentQuery = contents.AsQueryable();

        // Filter by ContentTypeId
        if (request.ContentTypeId.HasValue)
        {
            contentQuery = contentQuery.Where(c => c.ContentTypeId == request.ContentTypeId.Value);
        }

        // Filter by ProfileId (Kid profile age restriction)
        if (request.ProfileId.HasValue)
        {
            var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId.Value, cancellationToken);
            if (profile != null)
            {
                var profileType = await _unitOfWork.ProfileTypeRepository.GetByIdAsync(profile.ProfileTypeId, cancellationToken);
                if (profileType?.Name == "Kid")
                {
                    contentQuery = contentQuery.Where(c => c.AgeRating <= KidMaxAgeRating);
                }
            }
        }

        // Filter by CategoryIds
        if (request.CategoryIds != null && request.CategoryIds.Any())
        {
            var allContentCategories = await _unitOfWork.ContentCategoryRepository.GetAllAsync(cancellationToken);
            var contentIdsWithCategories = allContentCategories
                .Where(cc => request.CategoryIds.Contains(cc.CategoryId))
                .Select(cc => cc.ContentId)
                .Distinct()
                .ToHashSet();

            contentQuery = contentQuery.Where(c => contentIdsWithCategories.Contains(c.Id));
        }

        var filteredContents = contentQuery.ToList();
        var totalCount = filteredContents.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        // Get lookup dictionaries
        var contentTypes = await _unitOfWork.ContentTypeRepository.GetAllAsync(cancellationToken);
        var contentTypeDict = contentTypes.ToDictionary(ct => ct.Id, ct => ct);

        var allCategories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);
        var categoryDict = allCategories.ToDictionary(c => c.Id, c => c);

        // Paginate and map to DTOs
        var pagedContents = filteredContents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var contentDtos = new List<ContentBasedProfileDto>();

        foreach (var content in pagedContents)
        {
            var contentCategories = await _unitOfWork.ContentCategoryRepository.FindAsync(
                cc => cc.ContentId == content.Id, cancellationToken);

            var categories = contentCategories
                .Where(cc => categoryDict.ContainsKey(cc.CategoryId))
                .Select(cc => new CategoryDto
                {
                    Id = cc.CategoryId,
                    NameEn = categoryDict[cc.CategoryId].NameEn,
                    NameAr = categoryDict[cc.CategoryId].NameAr
                })
                .ToList();

            var contentType = contentTypeDict.GetValueOrDefault(content.ContentTypeId);

            contentDtos.Add(new ContentBasedProfileDto
            {
                Id = content.Id,
                TitleEn = content.TitleEn,
                TitleAr = content.TitleAr,
                DescriptionEn = content.DescriptionEn,
                DescriptionAr = content.DescriptionAr,
                ContentTypeId = content.ContentTypeId,
                ContentTypeNameEn = contentType?.NameEn ?? "",
                ContentTypeNameAr = contentType?.NameAr ?? "",
                ThumbnailUrl = content.ThumbnailUrl,
                BannerUrl = content.BannerUrl,
                Duration = content.Duration,
                VideoUrl = content.VideoUrl,
                ReleaseDate = content.ReleaseDate,
                AgeRating = content.AgeRating,
                Categories = categories,
                EpisodeCount = content.Episodes?.Count ?? 0
            });
        }

        return new GetFilteredContentResult(contentDtos, totalCount, request.PageNumber, request.PageSize, totalPages);
    }
}