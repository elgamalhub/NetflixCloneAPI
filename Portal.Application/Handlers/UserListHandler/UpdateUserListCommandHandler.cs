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
    public class UpdateUserListCommandHandler : IRequestHandler<UpdateUserListCommand, UpdateUserListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UpdateUserListResult> Handle(UpdateUserListCommand request, CancellationToken cancellationToken)
        {
            var userList = await _unitOfWork.UserListRepository.GetByIdAsync(request.ListId, cancellationToken);

            if (userList == null)
            {
                return new UpdateUserListResult(false, "List not found");
            }

            // Verify ownership
            if (userList.UserId != request.UserId)
            {
                return new UpdateUserListResult(false, "You don't have permission to update this list");
            }

            userList.UpdateInfo(
                request.NameEn,
                request.NameAr,
                request.DescriptionEn,
                request.DescriptionAr,
                request.IsPublic
            );

            await _unitOfWork.UserListRepository.UpdateAsync(userList, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new UpdateUserListResult(true, "List updated successfully");
        }
    }
}
