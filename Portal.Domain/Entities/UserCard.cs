namespace Portal.Domain.Entities;

/// <summary>
/// Stores tokenized credit/debit card information for users
/// For security: Never store full card numbers or CVV
/// </summary>
public class UserCard
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Card details (tokenized and safe to store)
  public string CardHolderName { get; set; } = null!;
    public string Last4Digits { get; set; } = null!; // Last 4 digits only
    public string Brand { get; set; } = null!; // Visa, MasterCard, Amex, etc.
    public int ExpiryMonth { get; set; } // 1-12
    public int ExpiryYear { get; set; } // YYYY
    
    // Payment gateway token (NOT the actual card number)
    public string Token { get; set; } = null!; // Token from Stripe/PayPal/etc.
    public string? PaymentGateway { get; set; } // "Stripe", "PayPal", "Fawry"

    // Card status
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsExpired => DateTime.UtcNow.Year > ExpiryYear || 
        (DateTime.UtcNow.Year == ExpiryYear && DateTime.UtcNow.Month > ExpiryMonth);

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Billing address (optional)
    public string? BillingAddressLine1 { get; set; }
    public string? BillingAddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }

    public void MarkAsDefault()
    {
   IsDefault = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UnmarkAsDefault()
    {
        IsDefault = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
 IsActive = false;
     DeletedAt = DateTime.UtcNow;
    }
}
