namespace Portal.Domain.Entities;

/// <summary>
/// Lookup table for profile types (Adult, Kid)
/// </summary>
public class ProfileType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!; // "Adult", "Kid"
    public string DisplayName { get; set; } = null!; // "Adult", "Kids"
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<Profile> Profiles { get; set; } = new List<Profile>();
}
