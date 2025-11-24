using MediatR;
using Portal.Application.Queries.Account;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Account
{
 public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, User?>
 {
 private readonly IUnitOfWork _unitOfWork;
 public GetUserByEmailQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<User?> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
 {
 return await _unitOfWork.UserRepository.GetByEmailAsync(request.Email, cancellationToken);
 }
 }
}
