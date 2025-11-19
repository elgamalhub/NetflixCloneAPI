namespace Portal.Application.DTOs.Payment;

/// <summary>
/// DTO for card payment with complete card details
/// </summary>
public class ProcessCardPaymentRequestDto
{
    public Guid SubscriptionPlanId { get; set; }
    
    // Card details
    public string CardHolderName { get; set; } = null!;
    public string CardNumber { get; set; } = null!;
    public string Cvv { get; set; } = null!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    
    // Optional
    public string? OfferCode { get; set; }
    public bool SaveCard { get; set; } = false;
    
    // Billing address (optional)
    public string? BillingAddressLine1 { get; set; }
    public string? BillingAddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
}

public class ProcessCardPaymentResponseDto
{
    public Guid PaymentId { get; set; }
    public Guid? UserCardId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string Last4Digits { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public bool SubscriptionActivated { get; set; }
    public bool ProfileCreated { get; set; }
    public bool CardSaved { get; set; }
}
