namespace Portal.Domain.Entities;

/// <summary>
/// Stores wallet payment information (e.g., mobile wallet payments)
/// </summary>
public class WalletPayment
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Wallet details
    public string PhoneNumber { get; set; } = null!;
    public string WalletProvider { get; set; } = null!; // "Vodafone Cash", "Orange Money", "Etisalat Cash", etc.
    
    // Payment reference
    public string? TransactionReference { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Completed, Failed
    
    // Linked payment
    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Additional metadata
    public string? MetaData { get; set; }

    public void MarkAsCompleted(string transactionReference)
    {
        Status = "Completed";
        TransactionReference = transactionReference;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = "Failed";
    }
}
