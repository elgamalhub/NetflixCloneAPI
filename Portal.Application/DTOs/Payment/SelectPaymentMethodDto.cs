namespace Portal.Application.DTOs.Payment;

/// <summary>
/// DTO for selecting payment method and returning plan details
/// </summary>
public class SelectPaymentMethodRequestDto
{
    public Guid SubscriptionPlanId { get; set; }
    public Guid PaymentTypeId { get; set; } // Card or Wallet
}

public class SelectPaymentMethodResponseDto
{
    public Guid SubscriptionPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    
    public Guid PaymentTypeId { get; set; }
    public string PaymentType { get; set; } = string.Empty; // "Card" or "Wallet"
    
    public string Message { get; set; } = string.Empty;
    public string NextStep { get; set; } = string.Empty; // "provide_card_details" or "provide_wallet_details"
}
