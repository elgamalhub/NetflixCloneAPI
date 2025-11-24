using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
 public class AccessDeviceConfiguration : IEntityTypeConfiguration<AccessDevice>
 {
 public void Configure(EntityTypeBuilder<AccessDevice> builder)
 {
 builder.HasKey(d => d.Id);
 builder.Property(d => d.DeviceType).IsRequired().HasMaxLength(100);
 builder.Property(d => d.BrowserOrApp).IsRequired().HasMaxLength(100);
 builder.Property(d => d.LastWatchedProfileName).HasMaxLength(100);
 builder.Property(d => d.DeviceIdentifier).IsRequired().HasMaxLength(200);
 builder.Property(d => d.IsCurrentDevice).IsRequired();
 builder.Property(d => d.LastWatchedAt).IsRequired();
 builder.HasIndex(d => d.UserId);
 builder.HasIndex(d => d.ProfileId);
 }
 }
}
