using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class OTPConfiguration : IEntityTypeConfiguration<OTP>
{
 public void Configure(EntityTypeBuilder<OTP> builder)
 {
 builder.HasKey(e => e.Id);
 builder.Property(e => e.Code).IsRequired().HasMaxLength(10);
 builder.Property(e => e.CreatedAt).IsRequired();
 builder.Property(e => e.ExpiryDate).IsRequired();
 builder.Property(e => e.IsUsed).IsRequired();
 builder.HasOne(e => e.User)
 .WithMany(u => u.OTPs)
 .HasForeignKey(e => e.UserId)
 .OnDelete(DeleteBehavior.Cascade);
 builder.HasIndex(e => new { e.UserId, e.Code });
 }
}
