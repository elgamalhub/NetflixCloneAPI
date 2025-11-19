namespace Portal.Domain.Entities;

/// <summary>
/// Lookup table for payment types (Cash, Card, etc.)
/// </summary>
public class PaymentType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!; // "Cash", "Card"
    public string DisplayNameEn { get; set; } = null!;
    public string DisplayNameAr { get; set; } = null!;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
