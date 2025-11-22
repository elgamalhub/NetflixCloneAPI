namespace Portal.Application.DTOs.Payment;

public class StripePaymentLinkRequest
{
    public Guid SubscriptionPlanId { get; set; }
    public string? OfferCode { get; set; }
    public string SuccessUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;
}

public class StripePaymentLinkResponse
{
    public string PaymentLinkUrl { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
}

public class StripeCheckoutSuccessResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public Guid? SubscriptionId { get; set; }
    public string? TransactionId { get; set; }
}
