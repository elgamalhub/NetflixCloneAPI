using Google;
using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Data.Seeders;

public static class SubscriptionPlanSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Check if plans already exist
        if (await context.SubscriptionPlans.AnyAsync())
            return;

        var plans = new List<SubscriptionPlan>
        {
            new SubscriptionPlan
            {
                Id = Guid.NewGuid(),
                Name = "Basic",
                DisplayName = "Basic",
                Description = "720p",
                MonthlyPrice = 100,
                Currency = "EGP",
                Resolution = "720p (HD)",
                VideoQuality = "Good",
                HasHDR = false,
                HasSpatialAudio = false,
                MaxConcurrentStreams = 1,
                MaxDownloadDevices = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                Id = Guid.NewGuid(),
                Name = "Standard",
                DisplayName = "Standard",
                Description = "1080p",
                MonthlyPrice = 170,
                Currency = "EGP",
                Resolution = "1080p (Full HD)",
                VideoQuality = "Great",
                HasHDR = false,
                HasSpatialAudio = false,
                MaxConcurrentStreams = 2,
                MaxDownloadDevices = 2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                Id = Guid.NewGuid(),
                Name = "Premium",
                DisplayName = "Premium",
                Description = "4K + HDR",
                MonthlyPrice = 240,
                Currency = "EGP",
                Resolution = "4K (Ultra HD) + HDR",
                VideoQuality = "Best",
                HasHDR = true,
                HasSpatialAudio = true,
                MaxConcurrentStreams = 4,
                MaxDownloadDevices = 6,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.SubscriptionPlans.AddRangeAsync(plans);
        await context.SaveChangesAsync();
    }
}