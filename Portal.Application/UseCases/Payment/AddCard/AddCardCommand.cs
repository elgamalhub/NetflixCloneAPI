using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.AddCard;

public class AddCardCommand : IRequest<ApiResponse<UserCardDto>>
{
    public Guid UserId { get; set; }
    public string CardHolderName { get; set; } = null!;
    public string CardNumber { get; set; } = null!;
    public string Cvv { get; set; } = null!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public bool SetAsDefault { get; set; }
    public string? BillingAddressLine1 { get; set; }
    public string? BillingAddressLine2 { get; set; }
  public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
}
