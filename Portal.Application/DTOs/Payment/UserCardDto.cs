namespace Portal.Application.DTOs.Payment;

public class AddCardRequestDto
{
    public string CardHolderName { get; set; } = null!;
    public string CardNumber { get; set; } = null!; // Will be tokenized, never stored
  public string Cvv { get; set; } = null!; // Never stored
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public bool SetAsDefault { get; set; } = false;
    
    // Billing address (optional)
public string? BillingAddressLine1 { get; set; }
    public string? BillingAddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
}

public class UserCardDto
{
    public Guid Id { get; set; }
    public string CardHolderName { get; set; } = null!;
    public string Last4Digits { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public int ExpiryMonth { get; set; }
  public int ExpiryYear { get; set; }
    public bool IsDefault { get; set; }
    public bool IsExpired { get; set; }
    public string? PaymentGateway { get; set; }
}
