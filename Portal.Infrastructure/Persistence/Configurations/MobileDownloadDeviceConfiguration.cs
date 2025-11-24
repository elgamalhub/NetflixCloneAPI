using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class MobileDownloadDeviceConfiguration : IEntityTypeConfiguration<MobileDownloadDevice>
    {
        public void Configure(EntityTypeBuilder<MobileDownloadDevice> builder)
        {
            builder.HasKey(d => d.Id);
            builder.Property(d => d.UserId).IsRequired();
            builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
            builder.HasMany(d => d.Downloads).WithOne(dl => dl.MobileDevice).HasForeignKey(dl => dl.MobileDeviceId);
            builder.HasIndex(d => d.UserId);
        }
    }

    public class MobileDownloadConfiguration : IEntityTypeConfiguration<MobileDownload>
    {
        public void Configure(EntityTypeBuilder<MobileDownload> builder)
        {
            builder.HasKey(dl => dl.Id);
            builder.Property(dl => dl.ContentId).IsRequired();
            builder.Property(dl => dl.DownloadedAt).IsRequired();
        }
    }
}
