using Portal.Domain.Exceptions.UserExceptions;

namespace Portal.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string? phoneNumber { get; set; }
    public DateTime CreatedAt { get; set; } // <-- public setter for seeding
    public DateTime? ModifiedAt { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsActive { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiryTime { get; private set; }
    public Guid RoleId { get; set; }
    public Role Role { get; set; }
    // Navigation Properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<OTP> OTPs { get; set; } = new List<OTP>();
    public ICollection<UserToken> ActivationTokens { get; set; } = new List<UserToken>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    // Registration flow tracking
    public bool HasCompletedOnboarding { get; set; } = false;
    public bool HasCompletedPayment { get; set; } = false; // NEW: Track payment completion
    
    public Guid? CurrentSubscriptionPlanId { get; set; }
    public SubscriptionPlan? CurrentSubscriptionPlan { get; set; }
    
    public UserRegistrationProgress? RegistrationProgress { get; set; }
    
    // Profiles - Netflix-style user profiles
    public ICollection<Profile> Profiles { get; set; } = new List<Profile>();

    // Private constructor for EF Core
    private User() { }

    public User(string email, Guid roleId)
    {
        if (string.IsNullOrWhiteSpace(email))
      throw new EmailRequiredException();

        Id = Guid.NewGuid();
        Email = email;
        PasswordHash = string.Empty;
        CreatedAt = DateTime.UtcNow;
        IsEmailVerified = false;
        IsActive = true;
        RoleId = roleId;
    }

    // For seed data with specific ID
    public User(Guid id, Guid roleId, string email, string passwordHash, string fullName, string phoneNumber, string address, bool isEmailVerified = false)
    {
      Id = id;
 Email = email;
    PasswordHash = passwordHash;
    CreatedAt = DateTime.UtcNow;
   IsEmailVerified = isEmailVerified;
        IsActive = true;
        RoleId = roleId;
    }

    public void VerifyEmail()
    {
     IsEmailVerified = true;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
      IsActive = false;
        ModifiedAt = DateTime.UtcNow;
}

    public void Activate()
    {
        // Allow activation regardless of current state
        IsActive = true;
  IsEmailVerified = true;
        ModifiedAt = DateTime.UtcNow;
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
  throw new PasswordRequiredException();

        PasswordHash = passwordHash;
    ModifiedAt = DateTime.UtcNow;
    }
    
    public void MarkPaymentCompleted()
    {
        HasCompletedPayment = true;
        ModifiedAt = DateTime.UtcNow;
    }
    public void UpdatePhoneNumber(string phone) => phoneNumber = phone;
    public Guid? PaymentTypeId { get; set; }

    public void UpdateEmail(string email)
    {
     if (string.IsNullOrWhiteSpace(email))
 throw new EmailRequiredException();
 Email = email.Trim().ToLowerInvariant();
 ModifiedAt = DateTime.UtcNow;
}
}