using MediatR;
using Portal.Application.Queries.SavedContentQueries;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ProfileSavedContentHandler
{
    public class GetMyListQueryHandler : IRequestHandler<GetMyListQuery, List<SavedContentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetMyListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SavedContentDto>> Handle(GetMyListQuery request, CancellationToken cancellationToken)
        {
            var savedContents = await _unitOfWork.ProfileSavedContentRepository.FindAsync(
                sc => sc.ProfileId == request.ProfileId,
                cancellationToken
            );

            var savedList = savedContents.OrderBy(sc => sc.DisplayOrder).ToList();
            var contentIds = savedList.Select(sc => sc.ContentId).ToList();

            var contents = await _unitOfWork.ContentRepository.FindAsync(
                c => contentIds.Contains(c.Id),
                cancellationToken
            );

            var contentDict = contents.ToDictionary(c => c.Id, c => c);

            return savedList.Select(sc =>
            {
                var content = contentDict.GetValueOrDefault(sc.ContentId);
                return new SavedContentDto
                {
                    Id = sc.Id,
                    ContentId = sc.ContentId,
                    TitleEn = content?.TitleEn ?? "",
                    TitleAr = content?.TitleAr ?? "",
                    ThumbnailUrl = content?.ThumbnailUrl ?? "",
                    BannerUrl = content?.BannerUrl ?? "",
                    DisplayOrder = sc.DisplayOrder,
                    AddedAt = sc.AddedAt
                };
            }).ToList();
        }
    }
}
