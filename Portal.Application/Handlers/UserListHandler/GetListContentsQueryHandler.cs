using MediatR;
using Portal.Application.Queries.ContentReactionsQueryies;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.UserListHandler
{
    public class GetListContentsQueryHandler : IRequestHandler<GetListContentsQuery, UserListDetailsDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetListContentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserListDetailsDto?> Handle(GetListContentsQuery request, CancellationToken cancellationToken)
        {
            var userList = await _unitOfWork.UserListRepository.GetByIdAsync(request.ListId, cancellationToken);

            if (userList == null)
            {
                return null;
            }

            // Check permissions
            if (!userList.IsPublic && request.RequestingUserId != userList.UserId)
            {
                throw new UnauthorizedAccessException("You don't have permission to view this list");
            }

            var items = await _unitOfWork.UserListItemRepository.FindAsync(
                i => i.UserListId == request.ListId,
                cancellationToken
            );

            var itemsList = items.OrderBy(i => i.DisplayOrder).ToList();
            var contentIds = itemsList.Select(i => i.ContentId).ToList();

            var contents = await _unitOfWork.ContentRepository.FindAsync(
                c => contentIds.Contains(c.Id),
                cancellationToken
            );

            var contentDict = contents.ToDictionary(c => c.Id, c => c);

            var listItems = itemsList.Select(item =>
            {
                var content = contentDict.GetValueOrDefault(item.ContentId);
                return new UserListContentItemDto
                {
                    ItemId = item.Id,
                    ContentId = item.ContentId,
                    TitleEn = content?.TitleEn ?? "",
                    TitleAr = content?.TitleAr ?? "",
                    ThumbnailUrl = content?.ThumbnailUrl ?? "",
                    Notes = item.Notes,
                    DisplayOrder = item.DisplayOrder,
                    AddedAt = item.AddedAt
                };
            }).ToList();

            return new UserListDetailsDto
            {
                ListId = userList.Id,
                NameEn = userList.NameEn,
                NameAr = userList.NameAr,
                DescriptionEn = userList.DescriptionEn,
                DescriptionAr = userList.DescriptionAr,
                IsPublic = userList.IsPublic,
                Items = listItems
            };
        }
    }
}
