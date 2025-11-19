using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessWalletPayment;

public class ProcessWalletPaymentCommand : IRequest<ApiResponse<ProcessWalletPaymentResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string WalletProvider { get; set; } = null!;
    public string? OfferCode { get; set; }
}
