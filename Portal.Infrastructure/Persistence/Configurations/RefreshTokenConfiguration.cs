using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
 public void Configure(EntityTypeBuilder<RefreshToken> builder)
 {
 builder.HasKey(e => e.Id);
 builder.Property(e => e.Token).IsRequired().HasMaxLength(500);
 builder.Property(e => e.CreatedAt).IsRequired();
 builder.Property(e => e.ExpiryDate).IsRequired();
 builder.Property(e => e.IsRevoked).IsRequired();
 builder.HasOne(e => e.User)
 .WithMany(u => u.RefreshTokens)
 .HasForeignKey(e => e.UserId)
 .OnDelete(DeleteBehavior.Cascade);
 builder.HasIndex(e => e.Token).IsUnique();
 }
}
