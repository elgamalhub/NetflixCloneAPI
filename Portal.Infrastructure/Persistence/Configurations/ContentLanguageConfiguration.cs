using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class ContentLanguageConfiguration : IEntityTypeConfiguration<ContentLanguage>
    {
        public void Configure(EntityTypeBuilder<ContentLanguage> builder)
        {
            builder.ToTable("ContentLanguages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasOne(x => x.Content)
                   .WithMany()
                   .HasForeignKey(x => x.ContentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Language)
       .WithMany()
       .HasForeignKey(x => x.LanguageId)
       .OnDelete(DeleteBehavior.Restrict)
       .HasConstraintName("FK_ContentLanguages_Lookups_LanguageId");


        }
    }
}
