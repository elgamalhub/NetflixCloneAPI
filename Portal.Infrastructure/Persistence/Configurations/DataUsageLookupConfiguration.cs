using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class DataUsageLookupConfiguration : IEntityTypeConfiguration<DataUsageLookup>
{
 public void Configure(EntityTypeBuilder<DataUsageLookup> builder)
 {
 builder.HasKey(e => e.Id);
 builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
 }
}
