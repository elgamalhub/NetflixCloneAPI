using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class PlanTypeConfiguration : IEntityTypeConfiguration<PlanType>
{
    public void Configure(EntityTypeBuilder<PlanType> builder)
    {
        builder.HasKey(pt => pt.Id);

        builder.Property(pt => pt.Name)
 .IsRequired()
            .HasMaxLength(50);

        builder.Property(pt => pt.DisplayNameEn)
   .IsRequired()
      .HasMaxLength(100);

   builder.Property(pt => pt.DisplayNameAr)
      .IsRequired()
       .HasMaxLength(100);

        builder.Property(pt => pt.DescriptionEn)
     .HasMaxLength(500);

        builder.Property(pt => pt.DescriptionAr)
            .HasMaxLength(500);

        builder.Property(pt => pt.DisplayOrder)
            .IsRequired();

        builder.Property(pt => pt.IsActive)
            .IsRequired()
      .HasDefaultValue(true);

        builder.Property(pt => pt.CreatedAt)
       .IsRequired();

        // Indexes
    builder.HasIndex(pt => pt.Name).IsUnique();
   builder.HasIndex(pt => pt.DisplayOrder);
        builder.HasIndex(pt => pt.IsActive);

        // Relationships
        builder
            .HasMany(pt => pt.Plans)
          .WithOne(p => p.PlanType)
     .HasForeignKey(p => p.PlanTypeId)
      .OnDelete(DeleteBehavior.Restrict);
    }
}
