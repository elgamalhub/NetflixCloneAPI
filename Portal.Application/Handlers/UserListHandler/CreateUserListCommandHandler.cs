using MediatR;
using Portal.Application.Commands.UserListComands;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.UserListHandler
{
    public class CreateUserListCommandHandler : IRequestHandler<CreateUserListCommand, CreateUserListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateUserListResult> Handle(CreateUserListCommand request, CancellationToken cancellationToken)
        {
            var listId = Guid.NewGuid();

            var userList = new Domain.Entities.UserList(
                listId,
                request.UserId,
                request.NameEn,
                request.NameAr,
                request.DescriptionEn,
                request.DescriptionAr,
                request.IsPublic
            );

            await _unitOfWork.UserListRepository.AddAsync(userList, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateUserListResult(listId, "List created successfully");
        }
    }
}
