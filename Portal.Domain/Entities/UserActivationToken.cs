// Portal.Domain/Entities/UserActivationToken.cs
using Portal.Domain.Entities;

public class UserActivationToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    public void MarkAsUsed()
    {
        if (IsUsed)
            throw new InvalidOperationException("Activation token already used.");

        IsUsed = true;
    }

}