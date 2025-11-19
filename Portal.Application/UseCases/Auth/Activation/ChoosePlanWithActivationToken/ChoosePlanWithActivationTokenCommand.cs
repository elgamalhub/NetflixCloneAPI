using MediatR;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlanWithActivationToken;

/// <summary>
/// Choose plan using activation token (no password-less registration flow)
/// </summary>
public class ChoosePlanWithActivationTokenCommand : IRequest<ApiResponse<ChoosePlanWithActivationTokenResponseDto>>
{
    public string ActivationToken { get; set; } = null!;
    public Guid SubscriptionPlanId { get; set; }
}
