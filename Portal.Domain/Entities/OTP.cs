namespace Portal.Domain.Entities;

public class OTP
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Code { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiryDate { get; private set; }
    public bool IsUsed { get; private set; }
    public DateTime? UsedAt { get; private set; }
    public string Purpose { get; set; } = "Login";

    // Navigation Properties
    public User User { get; set; } = null!;

    private OTP() { }


    // JUST FOR SEEDING
    public OTP(Guid id, Guid userId, string code, DateTime createdAt, DateTime expiryDate, bool isUsed)
    {
        Id = id;
        UserId = userId;
        Code = code;
        CreatedAt = createdAt;
        ExpiryDate = expiryDate;
        IsUsed = isUsed;
    }

    public OTP(Guid userId, string code, int expiryMinutes = 5)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Code = code;
        CreatedAt = DateTime.UtcNow;
        ExpiryDate = DateTime.UtcNow.AddMinutes(expiryMinutes);
        IsUsed = false;
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiryDate;

    public void MarkAsUsed()
    {
        IsUsed = true;
        UsedAt = DateTime.UtcNow;
    }

    public bool IsValid(string code)
    {
        return !IsUsed && !IsExpired();
    }
}
