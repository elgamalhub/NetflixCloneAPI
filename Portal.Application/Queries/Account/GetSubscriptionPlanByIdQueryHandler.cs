using MediatR;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Account;

public class GetSubscriptionPlanByIdQueryHandler : IRequestHandler<GetSubscriptionPlanByIdQuery, SubscriptionPlan?>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetSubscriptionPlanByIdQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<SubscriptionPlan?> Handle(GetSubscriptionPlanByIdQuery request, CancellationToken cancellationToken)
 {
 return await _unitOfWork.SubscriptionPlanRepository.GetByIdAsync(request.PlanId, cancellationToken);
 }
}
