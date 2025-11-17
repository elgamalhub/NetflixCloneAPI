using MediatR;
using Portal.Application.Commands.UserListComands;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.UserListHandler
{
    public class RemoveContentFromListCommandHandler : IRequestHandler<RemoveContentFromListCommand, RemoveContentFromListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveContentFromListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RemoveContentFromListResult> Handle(RemoveContentFromListCommand request, CancellationToken cancellationToken)
        {
            var userList = await _unitOfWork.UserListRepository.GetByIdAsync(request.ListId, cancellationToken);

            if (userList == null)
            {
                return new RemoveContentFromListResult(false, "List not found");
            }

            // Verify ownership
            if (userList.UserId != request.UserId)
            {
                return new RemoveContentFromListResult(false, "You don't have permission to modify this list");
            }

            var items = await _unitOfWork.UserListItemRepository.FindAsync(
                i => i.UserListId == request.ListId && i.ContentId == request.ContentId,
                cancellationToken
            );

            var item = items.FirstOrDefault();

            if (item == null)
            {
                return new RemoveContentFromListResult(false, "Content not found in this list");
            }

            userList.RemoveItem(request.ContentId);
            await _unitOfWork.UserListItemRepository.DeleteAsync(item.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new RemoveContentFromListResult(true, "Content removed from list successfully");
        }
    }
}
