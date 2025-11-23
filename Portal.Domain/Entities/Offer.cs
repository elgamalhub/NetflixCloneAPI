namespace Portal.Domain.Entities;

/// <summary>
/// Promotional offers and discounts
/// </summary>
public class Offer
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!; // Promo code (e.g., "SUMMER2024")
    public string NameEn { get; set; } = null!;
    public string NameAr { get; set; } = null!;
    public string DescriptionEn { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;

    // Discount details
    public decimal DiscountPercentage { get; set; } = 0; // 0-100
    public decimal? DiscountAmount { get; set; } = 0; // Fixed amount discount
    public decimal? MinimumPurchaseAmount { get; set; } = 0;

    // Validity
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Usage limits
 public int? MaxUsageCount { get; set; } // null = unlimited
    public int CurrentUsageCount { get; set; } = 0;
    public int? MaxUsagePerUser { get; set; }

    // Applicable to specific plans?
    public Guid? SubscriptionPlanId { get; set; }
    public SubscriptionPlan? SubscriptionPlan { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

  // Methods
    public bool IsValid()
    {
        var now = DateTime.UtcNow;
        return IsActive 
         && now >= StartDate 
            && now <= EndDate
         && (!MaxUsageCount.HasValue || CurrentUsageCount < MaxUsageCount.Value);
    }

    public decimal CalculateDiscount(decimal originalPrice)
  {
        if (DiscountAmount.HasValue)
  {
       return DiscountAmount.Value;
      }

        return originalPrice * (DiscountPercentage / 100);
    }

    public void IncrementUsage()
    {
        CurrentUsageCount++;
        UpdatedAt = DateTime.UtcNow;
    }
}
