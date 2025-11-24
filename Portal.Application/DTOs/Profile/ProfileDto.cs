namespace Portal.Application.DTOs.Profile;

public class ProfileDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string ProfileType { get; set; } = null!; // "Adult" or "Kid"
    public Guid ProfileTypeId { get; set; }
    public bool IsActive { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsLocked { get; set; }
    public bool IsPrimary { get; set; } // Added for /api/Profile endpoint
}
