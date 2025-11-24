using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class UserPromoCodeConfiguration : IEntityTypeConfiguration<UserPromoCode>
{
 public void Configure(EntityTypeBuilder<UserPromoCode> builder)
 {
 builder.HasKey(upc => upc.Id);
 builder.Property(upc => upc.UserId).IsRequired();
 builder.Property(upc => upc.PromoCodeId).IsRequired();
 builder.Property(upc => upc.RedeemedAt).IsRequired();
 builder.HasOne(upc => upc.PromoCode)
 .WithMany(p => p.UserPromoCodes)
 .HasForeignKey(upc => upc.PromoCodeId);
 }
}
