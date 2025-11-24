using MediatR;
using System;
using Portal.Domain.Entities;

namespace Portal.Application.Queries.Account;

public class GetSubscriptionPlanByIdQuery : IRequest<SubscriptionPlan?>
{
 public Guid PlanId { get; set; }
 public GetSubscriptionPlanByIdQuery(Guid planId) { PlanId = planId; }
}
