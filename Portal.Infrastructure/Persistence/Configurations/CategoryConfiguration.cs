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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category");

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
                .IsUnicode(true);

            builder.Property(x => x.DescriptionAr)
                .IsUnicode(true);
        }
    }
}
