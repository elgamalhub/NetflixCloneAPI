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
    public class AddContentToListCommandHandler : IRequestHandler<AddContentToListCommand, AddContentToListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddContentToListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AddContentToListResult> Handle(AddContentToListCommand request, CancellationToken cancellationToken)
        {
            var userList = await _unitOfWork.UserListRepository.GetByIdAsync(request.ListId, cancellationToken);

            if (userList == null)
            {
                throw new InvalidOperationException("List not found");
            }

            // Verify ownership
            if (userList.UserId != request.UserId)
            {
                throw new UnauthorizedAccessException("You don't have permission to modify this list");
            }

            // Check if content exists
            var content = await _unitOfWork.ContentRepository.GetByIdAsync(request.ContentId, cancellationToken);
            if (content == null)
            {
                throw new InvalidOperationException("Content not found");
            }

            // Check if content is already in the list
            var existingItems = await _unitOfWork.UserListItemRepository.FindAsync(
                i => i.UserListId == request.ListId && i.ContentId == request.ContentId,
                cancellationToken
            );

            if (existingItems.Any())
            {
                throw new InvalidOperationException("Content is already in this list");
            }

            // Get the next display order
            var allItems = await _unitOfWork.UserListItemRepository.FindAsync(
                i => i.UserListId == request.ListId,
                cancellationToken
            );
            var maxOrder = allItems.Any() ? allItems.Max(i => i.DisplayOrder) : 0;

            var itemId = Guid.NewGuid();
            var listItem = new Domain.Entities.UserListItem(
                itemId,
                request.ListId,
                request.ContentId,
                maxOrder + 1,
                request.Notes
            );

            userList.AddItem(listItem);
            await _unitOfWork.UserListItemRepository.AddAsync(listItem, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new AddContentToListResult(itemId, "Content added to list successfully");
        }
    }
}
