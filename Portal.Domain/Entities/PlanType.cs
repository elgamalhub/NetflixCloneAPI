namespace Portal.Domain.Entities;

/// <summary>
/// Lookup table for subscription plan types (Basic, Standard, Premium)
/// </summary>
public class PlanType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!; // "Basic", "Standard", "Premium"
    public string DisplayNameEn { get; set; } = null!;
    public string DisplayNameAr { get; set; } = null!;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public int DisplayOrder { get; set; } // For sorting: 1=Basic, 2=Standard, 3=Premium
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<SubscriptionPlan> Plans { get; set; } = new List<SubscriptionPlan>();
}
