using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
      .IsRequired()
   .HasMaxLength(100);

        builder.Property(p => p.AvatarUrl)
         .HasMaxLength(500);

    builder.Property(p => p.IsActive)
            .IsRequired()
      .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
       .IsRequired();

        builder.Property(p => p.IsLocked)
         .IsRequired()
         .HasDefaultValue(false);

        builder.Property(p => p.Email)
         .HasMaxLength(256);

        // NEW: DisplayLanguage and AudioLanguage columns
        builder.Property(p => p.DisplayLanguage)
         .HasMaxLength(256);

        builder.Property(p => p.AudioLanguage)
         .HasMaxLength(256);

        builder.Property(p => p.GameHandler)
         .HasMaxLength(100)
         .IsUnicode(false)
         .IsRequired(false);

        builder.Property(p => p.IsPrimary)
         .IsRequired()
         .HasDefaultValue(false);

        // Relationship: Profile -> User (Many-to-One)
        builder
  .HasOne(p => p.User)
    .WithMany(u => u.Profiles)
            .HasForeignKey(p => p.UserId)
      .OnDelete(DeleteBehavior.Cascade);

        // Relationship: Profile -> ProfileType (Many-to-One)
     builder
       .HasOne(p => p.ProfileType)
      .WithMany(pt => pt.Profiles)
 .HasForeignKey(p => p.ProfileTypeId)
   .OnDelete(DeleteBehavior.Restrict);

        // Indexes for performance
        builder.HasIndex(p => p.UserId);
   builder.HasIndex(p => p.ProfileTypeId);
        builder.HasIndex(p => new { p.UserId, p.IsActive });
        builder.HasIndex(p => p.GameHandler).IsUnique();

        builder.Property(p => p.PinCode)
            .HasMaxLength(20)
            .IsRequired(false);
    }
}
