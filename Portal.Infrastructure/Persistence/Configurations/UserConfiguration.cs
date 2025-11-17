using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
        builder.HasIndex(e => e.Email).IsUnique();
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.IsEmailVerified).IsRequired();
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);

        // User → Role (Many-to-One)
        builder
            .HasOne(u => u.Role)
            .WithMany() // Simplified to Many-to-One
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // User → CurrentSubscription (One-to-One)
        builder
            .HasOne(u => u.CurrentSubscription)
            .WithOne()
            .HasForeignKey<User>(u => u.CurrentSubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}


#region Old UserConfigurations
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Portal.Domain.Entities;

//namespace Portal.Infrastructure.Persistence.Configurations;

//public class UserConfiguration : IEntityTypeConfiguration<User>
//{
// public void Configure(EntityTypeBuilder<User> builder)
// {
// builder.HasKey(e => e.Id);
// builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
// builder.HasIndex(e => e.Email).IsUnique();
// builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
// builder.Property(e => e.FullName).IsRequired().HasMaxLength(200);
// builder.Property(e => e.PhoneNumber).HasMaxLength(20);
// builder.Property(e => e.Address).HasMaxLength(500);
// builder.Property(e => e.CreatedAt).IsRequired();
// builder.Property(e => e.IsEmailVerified).IsRequired();
// builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
// }
//}
#endregion