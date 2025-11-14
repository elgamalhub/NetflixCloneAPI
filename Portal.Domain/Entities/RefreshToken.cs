namespace Portal.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
 public string Token { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiryDate { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    // Navigation Properties
    public User User { get; set; } = null!;

    private RefreshToken() { }

    public RefreshToken(Guid userId, string token, int expiryDays = 7)
    {
     Id = Guid.NewGuid();
        UserId = userId;
        Token = token;
        CreatedAt = DateTime.UtcNow;
        ExpiryDate = DateTime.UtcNow.AddDays(expiryDays);
        IsRevoked = false;
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiryDate;

    public bool IsActive() => !IsRevoked && !IsExpired();

    public void Revoke()
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }
}
