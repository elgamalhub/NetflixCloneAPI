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
    public class DeleteUserListCommandHandler : IRequestHandler<DeleteUserListCommand, DeleteUserListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DeleteUserListResult> Handle(DeleteUserListCommand request, CancellationToken cancellationToken)
        {
            var userList = await _unitOfWork.UserListRepository.GetByIdAsync(request.ListId, cancellationToken);

            if (userList == null)
            {
                return new DeleteUserListResult(false, "List not found");
            }

            // Verify ownership
            if (userList.UserId != request.UserId)
            {
                return new DeleteUserListResult(false, "You don't have permission to delete this list");
            }

            await _unitOfWork.UserListRepository.DeleteAsync(request.ListId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new DeleteUserListResult(true, "List deleted successfully");
        }
    }
}
