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

        // Get plan types first
        var basicType = await context.Set<PlanType>()
            .FirstOrDefaultAsync(pt => pt.Name == "Basic");
        var standardType = await context.Set<PlanType>()
            .FirstOrDefaultAsync(pt => pt.Name == "Standard");
        var premiumType = await context.Set<PlanType>()
            .FirstOrDefaultAsync(pt => pt.Name == "Premium");

        if (basicType == null || standardType == null || premiumType == null)
        {
            // Plan types not seeded yet, skip
            return;
        }

        // Static GUIDs for plans
        var basicPlanId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var standardPlanId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var premiumPlanId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var plans = new List<SubscriptionPlan>
        {
            new SubscriptionPlan
            {
                Id = basicPlanId,
                PlanTypeId = basicType.Id,
                Name = "Basic",
                DisplayName = "Basic",
                DescriptionEn = "Good video quality in HD (720p)",
                DescriptionAr = "???? ????? ???? ???? ????? (720 ????)",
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
                Id = standardPlanId,
                PlanTypeId = standardType.Id,
                Name = "Standard",
                DisplayName = "Standard",
                DescriptionEn = "Great video quality in Full HD (1080p)",
                DescriptionAr = "???? ????? ????? ???? Full HD (1080 ????)",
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
                Id = premiumPlanId,
                PlanTypeId = premiumType.Id,
                Name = "Premium",
                DisplayName = "Premium",
                DescriptionEn = "Best video quality in Ultra HD (4K) + HDR",
                DescriptionAr = "???? ???? ????? ???? Ultra HD (4K) + HDR",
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