using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
   builder.HasKey(o => o.Id);

     builder.Property(o => o.Code)
     .IsRequired()
 .HasMaxLength(50);

   builder.Property(o => o.NameEn)
      .IsRequired()
    .HasMaxLength(200);

   builder.Property(o => o.NameAr)
     .IsRequired()
        .HasMaxLength(200);

builder.Property(o => o.DescriptionEn)
    .HasMaxLength(1000);

    builder.Property(o => o.DescriptionAr)
 .HasMaxLength(1000);

        builder.Property(o => o.DiscountPercentage)
       .HasColumnType("decimal(5,2)"); // Max 100.00%

   builder.Property(o => o.DiscountAmount)
  .HasColumnType("decimal(18,2)");

  builder.Property(o => o.MinimumPurchaseAmount)
 .HasColumnType("decimal(18,2)");

  builder.Property(o => o.StartDate)
   .IsRequired();

        builder.Property(o => o.EndDate)
   .IsRequired();

  builder.Property(o => o.IsActive)
   .IsRequired()
     .HasDefaultValue(true);

  builder.Property(o => o.CurrentUsageCount)
       .IsRequired()
       .HasDefaultValue(0);

        builder.Property(o => o.CreatedAt)
    .IsRequired();

        // Relationships
     builder
.HasOne(o => o.SubscriptionPlan)
     .WithMany()
       .HasForeignKey(o => o.SubscriptionPlanId)
     .OnDelete(DeleteBehavior.SetNull);

 // Indexes
  builder.HasIndex(o => o.Code).IsUnique();
   builder.HasIndex(o => o.IsActive);
      builder.HasIndex(o => new { o.StartDate, o.EndDate });
    }
}
