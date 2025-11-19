using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class UserCardConfiguration : IEntityTypeConfiguration<UserCard>
{
    public void Configure(EntityTypeBuilder<UserCard> builder)
    {
        builder.HasKey(uc => uc.Id);

        builder.Property(uc => uc.UserId)
            .IsRequired();

      builder.Property(uc => uc.CardHolderName)
   .IsRequired()
  .HasMaxLength(200);

        builder.Property(uc => uc.Last4Digits)
     .IsRequired()
      .HasMaxLength(4)
     .IsFixedLength();

        builder.Property(uc => uc.Brand)
  .IsRequired()
    .HasMaxLength(50); // Visa, MasterCard, etc.

     builder.Property(uc => uc.ExpiryMonth)
   .IsRequired();

        builder.Property(uc => uc.ExpiryYear)
  .IsRequired();

      builder.Property(uc => uc.Token)
     .IsRequired()
    .HasMaxLength(500); // Payment gateway token

     builder.Property(uc => uc.PaymentGateway)
        .HasMaxLength(50); // Stripe, PayPal, etc.

  builder.Property(uc => uc.IsDefault)
  .IsRequired()
    .HasDefaultValue(false);

  builder.Property(uc => uc.IsActive)
      .IsRequired()
       .HasDefaultValue(true);

        builder.Property(uc => uc.CreatedAt)
    .IsRequired();

        // Billing address properties
        builder.Property(uc => uc.BillingAddressLine1)
     .HasMaxLength(200);

        builder.Property(uc => uc.BillingAddressLine2)
       .HasMaxLength(200);

        builder.Property(uc => uc.City)
          .HasMaxLength(100);

 builder.Property(uc => uc.State)
       .HasMaxLength(100);

  builder.Property(uc => uc.ZipCode)
      .HasMaxLength(20);

        builder.Property(uc => uc.Country)
  .HasMaxLength(100);

 // Relationships
        builder
       .HasOne(uc => uc.User)
      .WithMany()
       .HasForeignKey(uc => uc.UserId)
   .OnDelete(DeleteBehavior.Cascade);

   // Indexes
        builder.HasIndex(uc => uc.UserId);
  builder.HasIndex(uc => new { uc.UserId, uc.IsDefault });
        builder.HasIndex(uc => new { uc.UserId, uc.IsActive });
    builder.HasIndex(uc => uc.Token).IsUnique(); // Token must be unique
    }
}
