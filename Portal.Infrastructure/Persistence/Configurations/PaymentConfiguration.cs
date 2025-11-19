using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);

      builder.Property(p => p.UserId)
 .IsRequired();

        builder.Property(p => p.PaymentTypeId)
        .IsRequired();

  builder.Property(p => p.TotalPrice)
         .IsRequired()
     .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Currency)
 .IsRequired()
      .HasMaxLength(10)
      .HasDefaultValue("EGP");

        builder.Property(p => p.Status)
   .IsRequired()
     .HasMaxLength(50)
       .HasDefaultValue("Pending");

     builder.Property(p => p.TransactionId)
       .HasMaxLength(200);

  builder.Property(p => p.PaymentMethod)
       .HasMaxLength(100);

      builder.Property(p => p.PaymentGateway)
        .HasMaxLength(100);

        builder.Property(p => p.MetaData)
            .HasColumnType("nvarchar(max)"); // JSON storage

        builder.Property(p => p.CreatedAt)
    .IsRequired();

     // Relationships
        builder
      .HasOne(p => p.User)
         .WithMany()
          .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
      .HasOne(p => p.PaymentType)
       .WithMany(pt => pt.Payments)
  .HasForeignKey(p => p.PaymentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

     // NEW: Relationship to UserCard (optional, for card payments)
builder
     .HasOne(p => p.UserCard)
 .WithMany()
        .HasForeignKey(p => p.UserCardId)
        .OnDelete(DeleteBehavior.SetNull);

  builder
.HasOne(p => p.SubscriptionPlan)
       .WithMany(sp => sp.Payments)
  .HasForeignKey(p => p.SubscriptionPlanId)
    .OnDelete(DeleteBehavior.SetNull);

        // Indexes
 builder.HasIndex(p => p.UserId);
      builder.HasIndex(p => p.PaymentTypeId);
        builder.HasIndex(p => p.SubscriptionPlanId);
     builder.HasIndex(p => p.UserCardId);
        builder.HasIndex(p => p.TransactionId);
        builder.HasIndex(p => p.Status);
   builder.HasIndex(p => p.CreatedAt);
    }
}
