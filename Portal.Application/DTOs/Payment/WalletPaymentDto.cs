namespace Portal.Application.DTOs.Payment;

/// <summary>
/// DTO for wallet payment processing
/// </summary>
public class ProcessWalletPaymentRequestDto
{
    public Guid SubscriptionPlanId { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string WalletProvider { get; set; } = null!; // "Vodafone Cash", "Orange Money", "Etisalat Cash"
    public string? OfferCode { get; set; }
}

public class ProcessWalletPaymentResponseDto
{
    public Guid PaymentId { get; set; }
    public Guid WalletPaymentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string WalletProvider { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? TransactionReference { get; set; }
    public bool SubscriptionActivated { get; set; }
    public bool ProfileCreated { get; set; }
}
