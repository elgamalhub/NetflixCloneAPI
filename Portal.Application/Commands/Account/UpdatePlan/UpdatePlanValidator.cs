using FluentValidation;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Account.UpdatePlan
{
    public class UpdatePlanValidator : AbstractValidator<UpdatePlanCommand>
    {
        public UpdatePlanValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.SubscriptionPlanId)
                .NotEmpty().WithMessage("Please select a subscription plan");
        }
    }
}
