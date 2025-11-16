using MediatR;
using Portal.Application.Queries.UserListQueries;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.UserListHandler
{
    public class GetUserListsQueryHandler : IRequestHandler<GetUserListsQuery, List<UserListSummaryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserListsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<UserListSummaryDto>> Handle(GetUserListsQuery request, CancellationToken cancellationToken)
        {
            var userLists = await _unitOfWork.UserListRepository.FindAsync(
                l => l.UserId == request.UserId,
                cancellationToken
            );

            var result = new List<UserListSummaryDto>();

            foreach (var list in userLists)
            {
                var items = await _unitOfWork.UserListItemRepository.FindAsync(
                    i => i.UserListId == list.Id,
                    cancellationToken
                );

                result.Add(new UserListSummaryDto
                {
                    Id = list.Id,
                    NameEn = list.NameEn,
                    NameAr = list.NameAr,
                    DescriptionEn = list.DescriptionEn,
                    DescriptionAr = list.DescriptionAr,
                    IsPublic = list.IsPublic,
                    ItemCount = items.Count(),
                    CreatedAt = list.CreatedAt,
                    UpdatedAt = list.UpdatedAt
                });
            }

            return result.OrderByDescending(l => l.UpdatedAt).ToList();
        }
    }
}
