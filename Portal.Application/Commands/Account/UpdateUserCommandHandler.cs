using MediatR;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Account;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
 private readonly IUnitOfWork _unitOfWork;
 public UpdateUserCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
 {
 await _unitOfWork.UserRepository.UpdateAsync(request.User, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return true;
 }
}
