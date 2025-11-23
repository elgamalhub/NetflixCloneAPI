using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class SubtitleAppearanceConfiguration : IEntityTypeConfiguration<SubtitleAppearance>
{
 public void Configure(EntityTypeBuilder<SubtitleAppearance> builder)
 {
 builder.HasKey(e => e.Id);
 builder.HasOne(e => e.Profile).WithMany().HasForeignKey(e => e.ProfileId);
 builder.Property(e => e.FontId).IsRequired();
 builder.Property(e => e.TextSizeId).IsRequired();
 builder.Property(e => e.ShadowId).IsRequired();
 builder.Property(e => e.BackgroundId).IsRequired();
 builder.Property(e => e.WindowId).IsRequired();
 }
}
