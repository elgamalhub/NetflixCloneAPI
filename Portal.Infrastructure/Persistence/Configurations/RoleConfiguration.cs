using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
 public void Configure(EntityTypeBuilder<Role> builder)
 {
 builder.HasKey(e => e.Id);
 builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
 builder.HasIndex(e => e.Name).IsUnique();
 builder.Property(e => e.Description).HasMaxLength(200);
 builder.Property(e => e.CreatedAt).IsRequired();
 }
}
