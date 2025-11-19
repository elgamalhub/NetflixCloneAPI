using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessCardPayment;

public class ProcessCardPaymentCommand : IRequest<ApiResponse<ProcessCardPaymentResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public string CardHolderName { get; set; } = null!;
    public string CardNumber { get; set; } = null!;
    public string Cvv { get; set; } = null!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string? OfferCode { get; set; }
    public bool SaveCard { get; set; }
    public string? BillingAddressLine1 { get; set; }
    public string? BillingAddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
}
