using MediatR;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Account;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, User?>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetUserByIdQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
 {
 return await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
 }
}
