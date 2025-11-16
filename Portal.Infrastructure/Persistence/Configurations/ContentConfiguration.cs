using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Portal.Infrastructure.Persistence.Configurations
{

    public class ContentConfiguration : IEntityTypeConfiguration<Content>
    {
        public void Configure(EntityTypeBuilder<Content> builder)
        {
            builder.ToTable("Content");

            builder.HasKey(x => x.Id);

            // Multilingual fields
            builder.Property(x => x.TitleEn)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode(true);

            builder.Property(x => x.TitleAr)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode(true);

            builder.Property(x => x.DescriptionEn)
                .IsUnicode(true);

            builder.Property(x => x.DescriptionAr)
                .IsUnicode(true);

            // Media
            builder.Property(x => x.ThumbnailUrl).HasMaxLength(500);
            builder.Property(x => x.BannerUrl).HasMaxLength(500);
            builder.Property(x => x.VideoUrl).HasMaxLength(500);

            // ContentType FK
            builder.HasOne<ContentType>()
                .WithMany()
                .HasForeignKey(x => x.ContentTypeId);

            // Episodes relation (1 : many)
            builder.HasMany(x => x.Episodes)
                .WithOne()
                .HasForeignKey(x => x.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Category Ids stored in a junction table (manual)
            builder.Ignore(x => x.CategoryIds);
        }
    }
}
