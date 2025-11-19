// Portal.Domain/Entities/UserActivationToken.cs
using Portal.Domain.Entities;
using Portal.Domain.Enums;

public class UserToken
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }

    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }

    // Activation, ResetPassword, ChangeEmail, Invite, etc.
    public TokenType TokenType { get; set; }

    // Navigation property
    public User? User { get; set; } = null!;


    public void MarkAsUsed()
    {
        IsUsed = true;
        UsedAt = DateTime.UtcNow;
    }

    public void Revoke()
    {
        if (IsRevoked)
            return;

        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }
    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
    public bool IsValid() => !IsUsed && !IsRevoked && !IsExpired();
}