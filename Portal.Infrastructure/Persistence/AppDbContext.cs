using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence.Configurations;
using System.Linq;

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
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        modelBuilder.ApplyConfiguration(new OTPConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new ContentConfiguration());
        modelBuilder.ApplyConfiguration(new EpisodeConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ContentTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ContentCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ContentViewConfiguration());
        modelBuilder.ApplyConfiguration(new EmotionConfiguration());
        modelBuilder.ApplyConfiguration(new ContentUserReactionConfiguration());
        modelBuilder.ApplyConfiguration(new ProfileSavedContentConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionPlanConfiguration());
        modelBuilder.ApplyConfiguration(new UserSubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new ProfileTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ProfileConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentLogConfiguration());
        modelBuilder.ApplyConfiguration(new ProfileParentControlConfiguration());
        modelBuilder.ApplyConfiguration(new PromoCodeConfiguration());
        modelBuilder.ApplyConfiguration(new UserPromoCodeConfiguration());
        modelBuilder.ApplyConfiguration(new AccessDeviceConfiguration());
        modelBuilder.ApplyConfiguration(new MobileDownloadDeviceConfiguration());
        modelBuilder.ApplyConfiguration(new MobileDownloadConfiguration());
        modelBuilder.ApplyConfiguration(new LookupConfiguration());
        SeedData.ConfigureSeedData(modelBuilder);
        modelBuilder.ApplyConfiguration(new ContentLanguageConfiguration());


        // Add precision for decimal properties to avoid EF Core warnings
        modelBuilder.Entity<Offer>(entity =>
        {
            entity.Property(e => e.DiscountAmount).HasPrecision(18,2);
            entity.Property(e => e.DiscountPercentage).HasPrecision(18,2);
            entity.Property(e => e.MinimumPurchaseAmount).HasPrecision(18,2);
        });
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(e => e.TotalPrice).HasPrecision(18,2);
        });
    }

    public DbSet<AccessDevice> AccessDevices { get; set; }
    public DbSet<MobileDownloadDevice> MobileDownloadDevices { get; set; }
    public DbSet<MobileDownload> MobileDownloads { get; set; }
    public DbSet<Lookup> Lookups { get; set; }
    public DbSet<ContentLanguage> ContentLanguages { get; set; }

}
