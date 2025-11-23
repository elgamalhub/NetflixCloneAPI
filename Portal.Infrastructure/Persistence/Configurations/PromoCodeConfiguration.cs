using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
 public void Configure(EntityTypeBuilder<PromoCode> builder)
 {
 builder.HasKey(p => p.Id);
 builder.Property(p => p.Code).IsRequired().HasMaxLength(50);
 builder.Property(p => p.ExpirationDate).IsRequired();

 builder.HasData(
 new PromoCode { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Code = "WELCOME10", ExpirationDate = DateTime.UtcNow.AddMonths(1) },
 new PromoCode { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Code = "SUMMER25", ExpirationDate = DateTime.UtcNow.AddMonths(2) },
 new PromoCode { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Code = "VIP50", ExpirationDate = DateTime.UtcNow.AddDays(10) }
 );
 }
}
