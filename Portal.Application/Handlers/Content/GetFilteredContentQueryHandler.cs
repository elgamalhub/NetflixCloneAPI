using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.CategoriesQueries;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace Portal.Application.Handlers.Content
{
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
            var contents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken, c => c.Episodes);
            var contentQuery = contents.AsQueryable();

            // Filter by ContentTypeId
            if (request.ContentTypeId.HasValue)
                contentQuery = contentQuery.Where(c => c.ContentTypeId == request.ContentTypeId.Value);

            // Filter by Availability based on ReleaseDate
            var now = DateTime.UtcNow;
            var availabilityFilter = request.AvailabilityFilter?.ToLower() ?? "available";
            contentQuery = availabilityFilter switch
            {
                "available" => contentQuery.Where(c => c.ReleaseDate <= now),
                "upcoming" => contentQuery.Where(c => c.ReleaseDate > now),
                "all" => contentQuery,
                _ => contentQuery.Where(c => c.ReleaseDate <= now)
            };

            // ===== إضافة فلتر البحث النصي =====
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var searchTerm = request.SearchText.Trim().ToLower();
                contentQuery = contentQuery.Where(c =>
                    (c.TitleEn != null && c.TitleEn.ToLower().Contains(searchTerm)) ||
                    (c.TitleAr != null && c.TitleAr.ToLower().Contains(searchTerm)) ||
                    (c.DescriptionEn != null && c.DescriptionEn.ToLower().Contains(searchTerm)) ||
                    (c.DescriptionAr != null && c.DescriptionAr.ToLower().Contains(searchTerm))
                );
            }

            // Collect restricted keywords
            var restrictedKeywords = new List<string>();

            if (request.RestrictedKeywords != null && request.RestrictedKeywords.Any())
            {
                restrictedKeywords.AddRange(request.RestrictedKeywords
                    .Where(k => !string.IsNullOrWhiteSpace(k))
                    .Select(k => k.Trim().ToLower()));
            }

            // Filter by Profile (Kid + Restricted Keywords + Age Rating from ParentControl)
            if (request.ProfileId.HasValue)
            {
                var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId.Value, cancellationToken);
                if (profile != null)
                {
                    var profileType = await _unitOfWork.ProfileTypeRepository.GetByIdAsync(profile.ProfileTypeId, cancellationToken);

                    // Apply Kid profile age restriction
                    if (profileType?.Name == "Kid")
                        contentQuery = contentQuery.Where(c => c.AgeRating <= KidMaxAgeRating);

                    // Apply Parent Control restrictions if enabled
                    if (request.UseProfileRestrictions)
                    {
                        var parentControl = await _unitOfWork.ProfileParentControlRepository
                            .FindAsync(pc => pc.ChosenProfileId == request.ProfileId.Value, cancellationToken);

                        var activeParentControl = parentControl.FirstOrDefault();

                        if (activeParentControl != null)
                        {
                            // Apply Age Rating restriction
                            contentQuery = contentQuery.Where(c => c.AgeRating <= activeParentControl.AgeRate);

                            // Apply Restriction keywords
                            if (!string.IsNullOrWhiteSpace(activeParentControl.Restriction))
                            {
                                var parentControlKeywords = activeParentControl.Restriction
                                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(k => k.Trim().ToLower())
                                    .Where(k => !string.IsNullOrWhiteSpace(k));

                                restrictedKeywords.AddRange(parentControlKeywords);
                            }
                        }
                    }
                }
            }

            // Apply restricted keywords filter
            if (restrictedKeywords.Any())
            {
                var uniqueKeywords = restrictedKeywords.Distinct().ToList();

                contentQuery = contentQuery.Where(c =>
                    !ContainsRestrictedKeywords(c.TitleEn, uniqueKeywords) &&
                    !ContainsRestrictedKeywords(c.TitleAr, uniqueKeywords) &&
                    !ContainsRestrictedKeywords(c.DescriptionEn, uniqueKeywords) &&
                    !ContainsRestrictedKeywords(c.DescriptionAr, uniqueKeywords)
                );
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

            // Filter by Release Year (only if specified)
            if (request.ReleaseYear.HasValue)
            {
                contentQuery = contentQuery.Where(c => c.ReleaseDate.Year == request.ReleaseYear.Value);
            }

            // Sorting
            var sortBy = request.SortBy?.ToLower() ?? "newest";
            contentQuery = sortBy switch
            {
                "title_asc" or "a-z" => contentQuery.OrderBy(c => c.TitleEn),
                "title_desc" or "z-a" => contentQuery.OrderByDescending(c => c.TitleEn),
                "release_date_asc" or "oldest" => contentQuery.OrderBy(c => c.ReleaseDate),
                "release_date_desc" or "newest" => contentQuery.OrderByDescending(c => c.ReleaseDate),
                _ => contentQuery.OrderByDescending(c => c.ReleaseDate)
            };

            // Filter by Language
            var allContentLanguages = await _unitOfWork.ContentLanguageRepository.GetAllAsync(cancellationToken);
            if (request.LanguageId.HasValue || !string.IsNullOrEmpty(request.LanguageType))
            {
                var filtered = allContentLanguages.AsQueryable();

                if (request.LanguageId.HasValue)
                    filtered = filtered.Where(cl => cl.LanguageId == request.LanguageId.Value);

                if (!string.IsNullOrEmpty(request.LanguageType))
                    filtered = filtered.Where(cl => cl.Type.ToLower() == request.LanguageType.ToLower());

                var filteredContentIds = filtered.Select(cl => cl.ContentId).Distinct().ToHashSet();
                contentQuery = contentQuery.Where(c => filteredContentIds.Contains(c.Id));
            }

            // Collect results
            var filteredContents = contentQuery.ToList();
            var totalCount = filteredContents.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // Lookup dictionaries
            var contentTypes = await _unitOfWork.ContentTypeRepository.GetAllAsync(cancellationToken);
            var contentTypeDict = contentTypes.ToDictionary(ct => ct.Id, ct => ct);

            var allCategories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);
            var categoryDict = allCategories.ToDictionary(c => c.Id, c => c);

            var allLookups = await _unitOfWork.LookupRepository.GetAllAsync(cancellationToken);
            var allLanguages = allLookups
                .Where(l => l.Type.Equals("Lang", StringComparison.OrdinalIgnoreCase))
                .ToList();
            var languageDict = allLanguages.ToDictionary(l => l.Id, l => l);

            // Pagination
            var pagedContents = filteredContents
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var pagedContentIds = pagedContents.Select(c => c.Id).ToList();

            // Load emotions and reactions
            var allEmotions = await _unitOfWork.EmotionRepository.GetAllAsync(cancellationToken);
            var emotionDict = allEmotions.ToDictionary(e => e.Id, e => e);

            var allReactions = await _unitOfWork.ContentUserReactionRepository
                .FindAsync(r => pagedContentIds.Contains(r.ContentId), cancellationToken);

            var reactionsByContent = allReactions
                .GroupBy(r => r.ContentId)
                .ToDictionary(g => g.Key, g => g.ToList());

            Dictionary<Guid, Domain.Entities.ContentUserReaction>? userReactions = null;
            if (request.ProfileId.HasValue)
            {
                var userReactionsList = await _unitOfWork.ContentUserReactionRepository
                    .FindAsync(r => r.ProfileId == request.ProfileId.Value && pagedContentIds.Contains(r.ContentId), cancellationToken);
                userReactions = userReactionsList.ToDictionary(r => r.ContentId, r => r);
            }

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

                var contentLanguages = allContentLanguages
                    .Where(cl => cl.ContentId == content.Id)
                    .Select(cl => new ContentLanguageDto
                    {
                        LanguageId = cl.LanguageId,
                        LanguageNameEn = languageDict.GetValueOrDefault(cl.LanguageId)?.NameEn ?? "",
                        LanguageNameAr = languageDict.GetValueOrDefault(cl.LanguageId)?.NameAr ?? "",
                        Type = cl.Type
                    })
                    .ToList();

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

                bool isInMyList = savedContentIds?.Contains(content.Id) ?? false;

                // Calculate if upcoming and days until release
                bool isUpcoming = content.ReleaseDate > now;
                int? daysUntilRelease = null;
                if (isUpcoming)
                {
                    daysUntilRelease = (int)Math.Ceiling((content.ReleaseDate - now).TotalDays);
                }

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
                    IsUpcoming = isUpcoming,
                    DaysUntilRelease = daysUntilRelease,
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
                    IsInMyList = isInMyList,
                    Languages = contentLanguages
                });
            }

            return new GetFilteredContentResult(contentDtos, totalCount, request.PageNumber, request.PageSize, totalPages);
        }

        private static bool ContainsRestrictedKeywords(string? text, List<string> keywords)
        {
            if (string.IsNullOrWhiteSpace(text) || !keywords.Any())
                return false;

            var lowerText = text.ToLower();

            return keywords.Any(keyword =>
            {
                var pattern = $@"\b{Regex.Escape(keyword)}\b";
                return Regex.IsMatch(lowerText, pattern, RegexOptions.IgnoreCase);
            });
        }
    }
}