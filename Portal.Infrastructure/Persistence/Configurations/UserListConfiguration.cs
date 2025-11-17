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
    public class UserListConfiguration : IEntityTypeConfiguration<UserList>
    {
        public void Configure(EntityTypeBuilder<UserList> builder)
        {
            builder.ToTable("UserList");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameEn)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(true);

            builder.Property(x => x.NameAr)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(true);

            builder.Property(x => x.DescriptionEn)
                .HasMaxLength(500)
                .IsUnicode(true);

            builder.Property(x => x.DescriptionAr)
                .HasMaxLength(500)
                .IsUnicode(true);

            builder.Property(x => x.IsPublic)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.UserListId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => new { x.UserId, x.IsPublic });
        }
    }
}
