using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
    {
        public void Configure(EntityTypeBuilder<Episode> builder)
        {
            builder.ToTable("Episode");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TitleEn)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode(true);

            builder.Property(x => x.TitleAr)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode(true);

            builder.Property(x => x.VideoUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.Season).IsRequired();
            builder.Property(x => x.EpisodeNumber).IsRequired();
        }
    }
}
