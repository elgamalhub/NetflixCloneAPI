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
    public class ProfileSavedContentConfiguration : IEntityTypeConfiguration<ProfileSavedContent>
    {
        public void Configure(EntityTypeBuilder<ProfileSavedContent> builder)
        {
            builder.ToTable("ProfileSavedContent");

            builder.HasKey(x => x.Id);

            // A profile can only save the same content once
            builder.HasIndex(x => new { x.ProfileId, x.ContentId })
                .IsUnique();

            builder.HasOne(x => x.Profile)
                .WithMany()
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Content)
                .WithMany()
                .HasForeignKey(x => x.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.AddedAt)
                .IsRequired();

            builder.HasIndex(x => x.ProfileId);
            builder.HasIndex(x => x.ContentId);
        }
    }
}
