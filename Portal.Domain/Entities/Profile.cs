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
    public bool IsLocked { get; private set; } = false; // New column
    public string? Email { get; private set; } // New column for locked profile OTP
    public string? GameHandler { get; set; } // Make public setter for transfer

    // NEW: Display and Audio language columns (comma-separated IDs)
    public string? DisplayLanguage { get; set; } // Make public setter for transfer
    public string? AudioLanguage { get; set; } // Make public setter for transfer

    public bool IsPrimary { get; set; } = false; // Make public setter for seeding
    public string? PinCode { get; set; } // New column for profile PIN code

    public string? RestrictedKeywords { get; set; } // Comma-separated keywords


    // Private constructor for EF Core
    private Profile() { }

  public Profile(Guid userId, string name, Guid profileTypeId, string? avatarUrl = null, bool isLocked = false, string? email = null)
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
      IsLocked = isLocked;
      Email = email;
    }

    // For seed data with specific ID
    public Profile(Guid id, Guid userId, string name, Guid profileTypeId, string? avatarUrl = null, bool isLocked = false, string? email = null)
    {
        Id = id;
   UserId = userId;
 Name = name;
 ProfileTypeId = profileTypeId;
        AvatarUrl = avatarUrl;
    IsActive = true;
     CreatedAt = DateTime.UtcNow;
     IsLocked = isLocked; // <-- FIXED: assign isLocked
     Email = email;
    }

    public void UpdateRestrictedKeywords(string? keywords)
    {
        RestrictedKeywords = keywords;
        ModifiedAt = DateTime.UtcNow;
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

    public void Lock()
    {
        IsLocked = true;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Unlock()
    {
        IsLocked = false;
        ModifiedAt = DateTime.UtcNow;
    }
    public void TransferTo(Guid newUserId)
    {
        if (newUserId == Guid.Empty)
            throw new ArgumentException("newUserId must be a valid GUID", nameof(newUserId));

        UserId = newUserId;
        ModifiedAt = DateTime.UtcNow;
    }
    public void UpdateLanguages(string? displayLanguage, string? audioLanguage)
 {
 DisplayLanguage = displayLanguage;
 AudioLanguage = audioLanguage;
 ModifiedAt = DateTime.UtcNow;
 }
 public void UpdateProfile(string name, string email, string? gameHandler)
 {
 if (!string.IsNullOrWhiteSpace(name))
 Name = name;
 if (!string.IsNullOrWhiteSpace(email))
 Email = email;
 if (!string.IsNullOrWhiteSpace(gameHandler))
 GameHandler = gameHandler;
 ModifiedAt = DateTime.UtcNow;
 }
 public void SetPrimary(bool isPrimary)
 {
 IsPrimary = isPrimary;
 ModifiedAt = DateTime.UtcNow;
 }
}







