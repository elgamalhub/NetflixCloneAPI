using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class ContentUserReactionConfiguration : IEntityTypeConfiguration<ContentUserReaction>
    {
        public void Configure(EntityTypeBuilder<ContentUserReaction> builder)
        {
            builder.ToTable("ContentUserReaction");

            builder.HasKey(x => x.Id);

            // A profile can only have one reaction per content
            builder.HasIndex(x => new { x.ContentId, x.ProfileId })
                .IsUnique();

            builder.HasOne(x => x.Content)
                .WithMany()
                .HasForeignKey(x => x.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Profile)
                .WithMany()
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Emotion)
                .WithMany()
                .HasForeignKey(x => x.EmotionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.ReactedAt)
                .IsRequired();

            builder.HasIndex(x => x.ContentId);
            builder.HasIndex(x => x.ProfileId);
            builder.HasIndex(x => x.EmotionId);
        }
    }
}
