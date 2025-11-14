namespace Portal.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string FullName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? ModifiedAt { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsActive { get; private set; }

    // Navigation Properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<OTP> OTPs { get; set; } = new List<OTP>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    private User() { }

    public User(string email, string passwordHash, string fullName, string phoneNumber, string address)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));
   
if (string.IsNullOrWhiteSpace(fullName))
   throw new ArgumentException("Full name cannot be empty.", nameof(fullName));

     Id = Guid.NewGuid();
        Email = email;
PasswordHash = passwordHash;
        FullName = fullName;
PhoneNumber = phoneNumber ?? string.Empty;
  Address = address ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
        IsEmailVerified = false;
  IsActive = true;
    }

    // For seed data with specific ID
    public User(Guid id, string email, string passwordHash, string fullName, string phoneNumber, string address, bool isEmailVerified = false)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Address = address;
        CreatedAt = DateTime.UtcNow;
        IsEmailVerified = isEmailVerified;
        IsActive = true;
    }

    public void UpdateProfile(string fullName, string phoneNumber, string address)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name cannot be empty.", nameof(fullName));

        FullName = fullName;
   PhoneNumber = phoneNumber;
Address = address;
        ModifiedAt = DateTime.UtcNow;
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
     IsActive = true;
        ModifiedAt = DateTime.UtcNow;
    }

    public void UpdatePasswordHash(string passwordHash)
  {
        if (string.IsNullOrWhiteSpace(passwordHash))
      throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));

        PasswordHash = passwordHash;
        ModifiedAt = DateTime.UtcNow;
    }
}
