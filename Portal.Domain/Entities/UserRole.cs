namespace Portal.Domain.Entities;

public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;

    private UserRole() { }

    public UserRole(Guid userId, Guid roleId)
    {
  UserId = userId;
      RoleId = roleId;
        AssignedAt = DateTime.UtcNow;
    }
}
