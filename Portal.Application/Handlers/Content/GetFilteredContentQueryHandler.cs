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
        var contents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken, c => c.Episodes);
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

        // Filter by Release Year
        if (request.ReleaseYear.HasValue)
        {
            contentQuery = contentQuery.Where(c => c.ReleaseDate.Year == request.ReleaseYear.Value);
            // Auto sort by ReleaseDate descending when year filter is applied
            contentQuery = contentQuery.OrderByDescending(c => c.ReleaseDate);
        }
        else
        {
            // Apply Sorting only if no ReleaseYear filter
            contentQuery = request.SortBy?.ToLower() switch
            {
                "title_asc" or "a-z" => contentQuery.OrderBy(c => c.TitleEn),
                "title_desc" or "z-a" => contentQuery.OrderByDescending(c => c.TitleEn),
                "release_date_asc" or "oldest" => contentQuery.OrderBy(c => c.ReleaseDate),
                "release_date_desc" or "newest" => contentQuery.OrderByDescending(c => c.ReleaseDate),
                _ => contentQuery.OrderByDescending(c => c.ReleaseDate) // Default: newest first
            };
        }
        // Filter by Language
        if (request.LanguageId.HasValue || !string.IsNullOrEmpty(request.LanguageType))
        {
            var allContentLanguages = await _unitOfWork.ContentLanguageRepository.GetAllAsync(cancellationToken);

            if (request.LanguageId.HasValue)
                allContentLanguages = allContentLanguages.Where(cl => cl.LanguageId == request.LanguageId.Value).ToList();

            if (!string.IsNullOrEmpty(request.LanguageType))
                allContentLanguages = allContentLanguages.Where(cl => cl.Type.ToLower() == request.LanguageType.ToLower()).ToList();

            var filteredContentIds = allContentLanguages.Select(cl => cl.ContentId).Distinct().ToHashSet();
            contentQuery = contentQuery.Where(c => filteredContentIds.Contains(c.Id));
        }

        var filteredContents = contentQuery.ToList();
        var totalCount = filteredContents.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        // Get lookup dictionaries
        var contentTypes = await _unitOfWork.ContentTypeRepository.GetAllAsync(cancellationToken);
        var contentTypeDict = contentTypes.ToDictionary(ct => ct.Id, ct => ct);

        var allCategories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);
        var categoryDict = allCategories.ToDictionary(c => c.Id, c => c);

        // Paginate
        var pagedContents = filteredContents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var pagedContentIds = pagedContents.Select(c => c.Id).ToList();

        // Load emotions data
        var allEmotions = await _unitOfWork.EmotionRepository.GetAllAsync(cancellationToken);
        var emotionDict = allEmotions.ToDictionary(e => e.Id, e => e);

        // Load all reactions for these contents
        var allReactions = await _unitOfWork.ContentUserReactionRepository
            .FindAsync(r => pagedContentIds.Contains(r.ContentId), cancellationToken);

        // Group reactions by content
        var reactionsByContent = allReactions
            .GroupBy(r => r.ContentId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Load user's reactions if profileId provided
        Dictionary<Guid, Domain.Entities.ContentUserReaction>? userReactions = null;
        if (request.ProfileId.HasValue)
        {
            var userReactionsList = await _unitOfWork.ContentUserReactionRepository
                .FindAsync(r => r.ProfileId == request.ProfileId.Value && pagedContentIds.Contains(r.ContentId), cancellationToken);
            userReactions = userReactionsList.ToDictionary(r => r.ContentId, r => r);
        }

        // Load saved content (My List) if profileId provided
        HashSet<Guid>? savedContentIds = null;
        if (request.ProfileId.HasValue)
        {
            var savedContents = await _unitOfWork.ProfileSavedContentRepository
                .FindAsync(s => s.ProfileId == request.ProfileId.Value && pagedContentIds.Contains(s.ContentId), cancellationToken);
            savedContentIds = savedContents.Select(s => s.ContentId).ToHashSet();
        }

        // Build DTOs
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

            // Get emotion summary for this content
            var emotionSummary = new List<EmotionSummaryDto>();
            if (reactionsByContent.TryGetValue(content.Id, out var reactions))
            {
                emotionSummary = reactions
                    .GroupBy(r => r.EmotionId)
                    .Select(g =>
                    {
                        var emotion = emotionDict.GetValueOrDefault(g.Key);
                        return new EmotionSummaryDto
                        {
                            EmotionId = g.Key,
                            NameEn = emotion?.NameEn ?? "",
                            NameAr = emotion?.NameAr ?? "",
                            Icon = emotion?.Icon ?? "",
                            Count = g.Count(),
                            DisplayOrder = emotion?.DisplayOrder ?? 0
                        };
                    })
                    .OrderBy(e => e.DisplayOrder)
                    .ToList();
            }

            // Get user's reaction
            UserReactionSummaryDto? userReaction = null;
            if (userReactions != null && userReactions.TryGetValue(content.Id, out var reaction))
            {
                var emotion = emotionDict.GetValueOrDefault(reaction.EmotionId);
                userReaction = new UserReactionSummaryDto
                {
                    EmotionId = reaction.EmotionId,
                    NameEn = emotion?.NameEn ?? "",
                    NameAr = emotion?.NameAr ?? "",
                    Icon = emotion?.Icon ?? "",
                    ReactedAt = reaction.ReactedAt
                };
            }

            // Check if in My List
            bool isInMyList = savedContentIds?.Contains(content.Id) ?? false;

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
                EpisodeCount = content.Episodes?.Count ?? 0,
                Episodes = content.Episodes?.Select(e => new EpisodeDto
                {
                    Id = e.Id,
                    TitleEn = e.TitleEn,
                    TitleAr = e.TitleAr,
                    VideoUrl = e.VideoUrl,
                    EpisodeNumber = e.EpisodeNumber,
                    SeasonNumber = e.Season
                }).ToList() ?? new List<EpisodeDto>(),
                Emotions = emotionSummary,
                UserReaction = userReaction,
                IsInMyList = isInMyList
            });
        }

        return new GetFilteredContentResult(contentDtos, totalCount, request.PageNumber, request.PageSize, totalPages);
    }
}