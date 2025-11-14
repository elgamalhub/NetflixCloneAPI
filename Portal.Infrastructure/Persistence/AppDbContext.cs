using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence.Configurations;

namespace Portal.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(warnings =>
 warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
 modelBuilder.ApplyConfiguration(new UserConfiguration());
 modelBuilder.ApplyConfiguration(new RoleConfiguration());
 modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
 modelBuilder.ApplyConfiguration(new OTPConfiguration());
 modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        SeedData.ConfigureSeedData(modelBuilder);
    }
}
