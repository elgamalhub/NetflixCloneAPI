namespace Portal.Application.DTOs.Profile;

public class UpdateProfileDto
{
 public Guid ProfileId { get; set; }
 public string Name { get; set; } = string.Empty;
 public string Email { get; set; } = string.Empty;
 public string? GameHandler { get; set; }
        
}

public class LockProfileDto
{
 public bool IsLocked { get; set; }
}

public class UpdateLanguagesDto
{
 public string? DisplayLanguage { get; set; }
 public string? AudioLanguage { get; set; }
}
