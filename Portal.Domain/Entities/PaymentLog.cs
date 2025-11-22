namespace Portal.Domain.Entities;

/// <summary>
/// Tracks all payment attempts and transactions for audit purposes
/// </summary>
public class PaymentLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }

    // Payment details
    public string PaymentGateway { get; set; } = string.Empty; // Stripe, PayPal, etc.
    public string PaymentMethod { get; set; } = string.Empty; // Card, Wallet, etc.
    public string Status { get; set; } = string.Empty; // Initiated, Processing, Success, Failed, Cancelled
    
    // Transaction details
    public string? TransactionId { get; set; }
    public string? SessionId { get; set; } // For Stripe checkout sessions
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";

    // Subscription details
    public Guid? SubscriptionPlanId { get; set; }
    public SubscriptionPlan? SubscriptionPlan { get; set; }

    // Offer/Discount
    public Guid? OfferId { get; set; }
    public Offer? Offer { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Error tracking
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }

    // Additional metadata (JSON for flexibility)
    public string? MetaData { get; set; }

    public void MarkAsSuccess(string? transactionId = null)
    {
        Status = "Success";
        TransactionId = transactionId;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string? errorMessage = null, string? errorCode = null)
    {
        Status = "Failed";
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCancelled()
    {
        Status = "Cancelled";
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(string status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
