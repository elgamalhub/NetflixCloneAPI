namespace Portal.Domain.Entities;

/// <summary>
/// User Profile - Netflix-style profiles for each user
/// </summary>
public class Profile
{
    public Guid Id { get; private set; }
  public Guid UserId { get; private set; }
    public User User { get; set; } = null!;
    
    public string Name { get; private set; } = null!; // Profile username
    public Guid ProfileTypeId { get; private set; }
    public ProfileType ProfileType { get; set; } = null!;
    
  public bool IsActive { get; private set; } = true;
    public string? AvatarUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ModifiedAt { get; private set; }

    // Private constructor for EF Core
    private Profile() { }

  public Profile(Guid userId, string name, Guid profileTypeId, string? avatarUrl = null)
    {
     if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Profile name cannot be empty.", nameof(name));

        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
   ProfileTypeId = profileTypeId;
        AvatarUrl = avatarUrl;
      IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    // For seed data with specific ID
    public Profile(Guid id, Guid userId, string name, Guid profileTypeId, string? avatarUrl = null)
    {
        Id = id;
   UserId = userId;
 Name = name;
 ProfileTypeId = profileTypeId;
        AvatarUrl = avatarUrl;
    IsActive = true;
     CreatedAt = DateTime.UtcNow;
    }

  public void UpdateName(string name)
    {
if (string.IsNullOrWhiteSpace(name))
       throw new ArgumentException("Profile name cannot be empty.", nameof(name));

        Name = name;
        ModifiedAt = DateTime.UtcNow;
    }

    public void UpdateAvatar(string avatarUrl)
    {
 AvatarUrl = avatarUrl;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        ModifiedAt = DateTime.UtcNow;
  }

    public void Deactivate()
    {
        IsActive = false;
        ModifiedAt = DateTime.UtcNow;
  }
}
