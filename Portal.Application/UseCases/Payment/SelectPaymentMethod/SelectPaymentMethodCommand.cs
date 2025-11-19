using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.SelectPaymentMethod;

public class SelectPaymentMethodCommand : IRequest<ApiResponse<SelectPaymentMethodResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public Guid PaymentTypeId { get; set; }
}
