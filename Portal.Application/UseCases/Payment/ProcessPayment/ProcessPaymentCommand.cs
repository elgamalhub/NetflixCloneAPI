using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessPayment;

public class ProcessPaymentCommand : IRequest<ApiResponse<PaymentResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public Guid PaymentTypeId { get; set; }
    public string? OfferCode { get; set; }
    public Guid? UserCardId { get; set; }
    public string? Notes { get; set; }
}
