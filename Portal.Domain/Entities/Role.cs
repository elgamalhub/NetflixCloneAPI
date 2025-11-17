namespace Portal.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTime CreatedAt { get; set; } // <-- public setter for seeding

    private Role() { }

    public Role(Guid id, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
 throw new ArgumentException("Role name cannot be empty.", nameof(name));

   Id = id;
      Name = name;
        Description = description ?? string.Empty;
 CreatedAt = DateTime.UtcNow;
    }

// Navigation Properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
