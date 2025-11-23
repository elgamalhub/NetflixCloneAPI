using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class PlaybackSettingConfiguration : IEntityTypeConfiguration<PlaybackSetting>
{
 public void Configure(EntityTypeBuilder<PlaybackSetting> builder)
 {
 builder.HasKey(e => e.Id);
 builder.HasOne(e => e.Profile).WithMany().HasForeignKey(e => e.ProfileId);
 builder.HasOne(e => e.DataUsage).WithMany().HasForeignKey(e => e.DataUsageId);
 builder.Property(e => e.AutoPlayNextEpisode).IsRequired();
 builder.Property(e => e.AutoPlayPreviews).IsRequired();
 }
}
