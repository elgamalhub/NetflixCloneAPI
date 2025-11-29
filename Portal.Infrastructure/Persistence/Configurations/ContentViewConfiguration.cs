using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class ContentViewConfiguration : IEntityTypeConfiguration<ContentView>
    {
        public void Configure(EntityTypeBuilder<ContentView> builder)
        {
            builder.ToTable("ContentView");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ProfileId).IsRequired();
            builder.Property(x => x.WatchDuration).IsRequired();
            builder.Property(x => x.WatchedAt).IsRequired();
            builder.Property(x => x.IsCompleted).IsRequired();

            builder.HasOne<Content>()
                .WithMany()
                .HasForeignKey(x => x.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Add relationship with Profile if needed
            builder.HasOne<Profile>()
                .WithMany()
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}