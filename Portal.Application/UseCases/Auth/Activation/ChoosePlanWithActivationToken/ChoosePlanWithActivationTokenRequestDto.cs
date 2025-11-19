namespace Portal.Application.UseCases.Auth.Activation.ChoosePlanWithActivationToken;

public class ChoosePlanWithActivationTokenRequestDto
{
    public string ActivationToken { get; set; } = null!;
    public Guid SubscriptionPlanId { get; set; }
}
