using System;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlan
{
    public class ChoosePlanRequestDto
    {
        public Guid SubscriptionPlanId { get; set; }
    }
}
