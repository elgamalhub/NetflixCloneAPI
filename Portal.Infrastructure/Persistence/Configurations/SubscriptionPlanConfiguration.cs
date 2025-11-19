using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
    builder.HasKey(sp => sp.Id);

        // NEW: PlanType relationship
        builder.Property(sp => sp.PlanTypeId)
            .IsRequired();

    builder.Property(sp => sp.Name)
      .IsRequired()
  .HasMaxLength(50);

        builder.Property(sp => sp.DisplayName)
            .IsRequired()
 .HasMaxLength(100);

        // NEW: Multilingual descriptions
        builder.Property(sp => sp.DescriptionEn)
  .IsRequired()
        .HasMaxLength(500);

        builder.Property(sp => sp.DescriptionAr)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(sp => sp.MonthlyPrice)
     .IsRequired()
            .HasColumnType("decimal(18,2)"); // Fix for the decimal precision warning

  builder.Property(sp => sp.Currency)
        .IsRequired()
       .HasMaxLength(10)
       .HasDefaultValue("EGP");

      builder.Property(sp => sp.Resolution)
         .IsRequired()
       .HasMaxLength(50);

  builder.Property(sp => sp.VideoQuality)
     .IsRequired()
 .HasMaxLength(50);

    builder.Property(sp => sp.HasHDR)
       .IsRequired()
.HasDefaultValue(false);

      builder.Property(sp => sp.HasSpatialAudio)
      .IsRequired()
  .HasDefaultValue(false);

      builder.Property(sp => sp.MaxConcurrentStreams)
    .IsRequired();

  builder.Property(sp => sp.MaxDownloadDevices)
  .IsRequired();

builder.Property(sp => sp.IsActive)
      .IsRequired()
  .HasDefaultValue(true);

      builder.Property(sp => sp.CreatedAt)
.IsRequired();

        // NEW: Relationships
        builder
       .HasOne(sp => sp.PlanType)
          .WithMany(pt => pt.Plans)
            .HasForeignKey(sp => sp.PlanTypeId)
   .OnDelete(DeleteBehavior.Restrict);

        // Index for performance
        builder.HasIndex(sp => sp.Name);
   builder.HasIndex(sp => sp.IsActive);
   builder.HasIndex(sp => sp.PlanTypeId);
    }
}
