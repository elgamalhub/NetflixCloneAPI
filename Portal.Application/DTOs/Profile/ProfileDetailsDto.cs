namespace Portal.Application.DTOs.Profile;

public class ProfileDetailsDto
{
 public Guid Id { get; set; }
 public Guid UserId { get; set; }
 public string Name { get; set; } = string.Empty;
 public string? Email { get; set; }
 public string? GameHandler { get; set; }
 public bool IsActive { get; set; }
 public bool IsLocked { get; set; }
 public string PinCode { get; set; }
 public string? AvatarUrl { get; set; }
 public string? DisplayLanguage { get; set; }
 public string? AudioLanguage { get; set; }
 public Guid ProfileTypeId { get; set; }
 public DateTime CreatedAt { get; set; }
 public DateTime? ModifiedAt { get; set; }
 public bool IsPrimary { get; set; } // Added to fix build error
}
