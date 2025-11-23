using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.CategoriesQueries;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    public class GetAllContentByBrofileIDQueryHandler : IRequestHandler<GetAllContentByBrofileIDQuery, GetAllContentByBrofileIDResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private const int KidMaxAgeRating = 13; // Kids can only see content rated 13 and below

        public GetAllContentByBrofileIDQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GetAllContentByBrofileIDResult> Handle(GetAllContentByBrofileIDQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Domain.Entities.Content> contents;

            // Get all content first
            if (request.ContentTypeId.HasValue)
            {
                contents = await _unitOfWork.ContentRepository.FindAsync(
                    c => c.ContentTypeId == request.ContentTypeId.Value,
                    cancellationToken
                );
            }
            else
            {
                contents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken);
            }

            // Apply profile-based filtering
            if (request.ProfileId.HasValue)
            {
                var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId.Value, cancellationToken);

                if (profile != null)
                {
                    var profileType = await _unitOfWork.ProfileTypeRepository.GetByIdAsync(profile.ProfileTypeId, cancellationToken);

                    // If it's a Kid profile, filter by age rating
                    if (profileType != null && profileType.Name == "Kid")
                    {
                        contents = contents.Where(c => c.AgeRating <= KidMaxAgeRating);
                    }
                }
            }

            var contentList = contents.ToList();
            var totalCount = contentList.Count;

            // Get content types and categories
            var contentTypes = await _unitOfWork.ContentTypeRepository.GetAllAsync(cancellationToken);
            var contentTypeDict = contentTypes.ToDictionary(ct => ct.Id, ct => ct);

            var allCategories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);
            var categoryDict = allCategories.ToDictionary(c => c.Id, c => c);

            var contentDtos = new List<ContentBasedProfileDto>();

            foreach (var content in contentList.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize))
            {
                var contentCategories = await _unitOfWork.ContentCategoryRepository.FindAsync(
                    cc => cc.ContentId == content.Id,
                    cancellationToken
                );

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
                    EpisodeCount = content.Episodes.Count
                });
            }

            return new GetAllContentByBrofileIDResult(contentDtos, totalCount);
        }
    }
}

