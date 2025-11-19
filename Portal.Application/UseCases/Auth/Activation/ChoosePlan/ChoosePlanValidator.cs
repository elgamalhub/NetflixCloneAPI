using FluentValidation;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlan;

public class ChoosePlanValidator : AbstractValidator<ChoosePlanCommand>
{
    public ChoosePlanValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.SubscriptionPlanId)
            .NotEmpty().WithMessage("Please select a subscription plan");
    }
}