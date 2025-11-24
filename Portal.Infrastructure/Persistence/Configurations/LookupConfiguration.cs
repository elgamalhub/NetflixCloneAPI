using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
 public class LookupConfiguration : IEntityTypeConfiguration<Lookup>
 {
 public void Configure(EntityTypeBuilder<Lookup> builder)
 {
 builder.HasKey(l => l.Id);
 builder.Property(l => l.NameAr).IsRequired().HasMaxLength(100);
 builder.Property(l => l.NameEn).IsRequired().HasMaxLength(100);
 builder.Property(l => l.Type).IsRequired().HasMaxLength(50);
 builder.HasIndex(l => l.Type);
 }
 }
}
