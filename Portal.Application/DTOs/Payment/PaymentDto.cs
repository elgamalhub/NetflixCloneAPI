namespace Portal.Application.DTOs.Payment;

public class PaymentRequestDto
{
    public Guid SubscriptionPlanId { get; set; }
    public Guid PaymentTypeId { get; set; }
    public string? OfferCode { get; set; }
    
    // For card payments
    public Guid? UserCardId { get; set; }
    
    // Metadata (optional)
    public string? Notes { get; set; }
}

public class PaymentResponseDto
{
    public Guid PaymentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public string? TransactionId { get; set; }
    public string Message { get; set; } = string.Empty;
    
    // For card payment, might need redirect URL
    public string? PaymentUrl { get; set; }
}

public class PaymentHistoryDto
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public string? TransactionId { get; set; }
}
