using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class ProfileTypeConfiguration : IEntityTypeConfiguration<ProfileType>
{
    public void Configure(EntityTypeBuilder<ProfileType> builder)
    {
builder.HasKey(pt => pt.Id);

        builder.Property(pt => pt.Name)
            .IsRequired()
            .HasMaxLength(50);

      builder.Property(pt => pt.DisplayName)
          .IsRequired()
         .HasMaxLength(100);

        builder.Property(pt => pt.Description)
         .HasMaxLength(500);

    builder.Property(pt => pt.IsActive)
  .IsRequired()
            .HasDefaultValue(true);

        builder.Property(pt => pt.CreatedAt)
   .IsRequired();

        // Index for performance
        builder.HasIndex(pt => pt.Name).IsUnique();
        builder.HasIndex(pt => pt.IsActive);
    }
}
