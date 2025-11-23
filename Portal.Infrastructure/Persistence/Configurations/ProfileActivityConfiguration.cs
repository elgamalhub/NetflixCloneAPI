using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class ProfileActivityConfiguration : IEntityTypeConfiguration<ProfileActivity>
{
 public void Configure(EntityTypeBuilder<ProfileActivity> builder)
 {
 builder.HasKey(e => e.Id);
 builder.Property(e => e.ViewDate).IsRequired();
 builder.HasOne(e => e.Profile).WithMany().HasForeignKey(e => e.ProfileId);
 builder.HasOne(e => e.Content).WithMany().HasForeignKey(e => e.ContentId);
 }
}
