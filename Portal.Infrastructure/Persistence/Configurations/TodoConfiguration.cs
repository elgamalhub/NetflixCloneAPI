using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations
{
 public class TodoConfiguration : IEntityTypeConfiguration<Todo>
 {
 public void Configure(EntityTypeBuilder<Todo> builder)
 {
 builder.HasKey(t => t.Id);
 builder.Property(t => t.NameAr).IsRequired().HasMaxLength(200);
 builder.Property(t => t.NameEn).IsRequired().HasMaxLength(200);
 builder.Property(t => t.DescriptionAr).HasMaxLength(1000);
 builder.Property(t => t.DescriptionEn).HasMaxLength(1000);
 builder.Property(t => t.IsCompleted).IsRequired();
 builder.Property(t => t.UserId).IsRequired();
 builder.Property(t => t.CreatedAt).IsRequired();
 builder.Property(t => t.UpdatedAt);
 }
 }
}
