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
    public class UserListItemConfiguration : IEntityTypeConfiguration<UserListItem>
    {
        public void Configure(EntityTypeBuilder<UserListItem> builder)
        {
            builder.ToTable("UserListItem");

            builder.HasKey(x => x.Id);

            // A content can only appear once in a user's list
            builder.HasIndex(x => new { x.UserListId, x.ContentId })
                .IsUnique();

            builder.HasOne<Content>()
                .WithMany()
                .HasForeignKey(x => x.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.Notes)
                .HasMaxLength(500)
                .IsUnicode(true);

            builder.Property(x => x.AddedAt)
                .IsRequired();

            builder.HasIndex(x => x.UserListId);
            builder.HasIndex(x => x.ContentId);
        }
    }
}
