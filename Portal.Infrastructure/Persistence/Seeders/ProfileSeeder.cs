using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Persistence.Seeders;

public static class ProfileSeeder
{
    // Pre-defined ProfileType IDs for consistency
    public static readonly Guid AdultProfileTypeId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid KidProfileTypeId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedProfileTypesAsync(context);
        await SeedUserProfilesAsync(context);
    }

    private static async Task SeedProfileTypesAsync(AppDbContext context)
    {
   // Check if profile types already exist
        if (await context.ProfileTypes.AnyAsync())
            return;

        var profileTypes = new List<ProfileType>
        {
     new ProfileType
     {
     Id = AdultProfileTypeId,
      Name = "Adult",
  DisplayName = "Adult",
Description = "Profile for adult users with access to all content",
                IsActive = true,
           CreatedAt = DateTime.UtcNow
            },
    new ProfileType
     {
       Id = KidProfileTypeId,
 Name = "Kid",
         DisplayName = "Kids",
    Description = "Profile for children with age-appropriate content only",
           IsActive = true,
        CreatedAt = DateTime.UtcNow
          }
        };

        await context.ProfileTypes.AddRangeAsync(profileTypes);
        await context.SaveChangesAsync();
    }

    private static async Task SeedUserProfilesAsync(AppDbContext context)
    {
        // Check if profiles already exist
        if (await context.Profiles.AnyAsync())
   return;

        // Find a user with an active subscription to seed profiles for
   var subscribedUser = await context.Users
            .Include(u => u.CurrentSubscription)
 .FirstOrDefaultAsync(u => u.CurrentSubscriptionPlanId != null 
           && u.HasCompletedOnboarding 
         && u.IsActive);

        if (subscribedUser == null)
        {
            // No subscribed users found, skip profile seeding
      return;
        }

        var profiles = new List<Profile>
 {
        new Profile(
    id: Guid.NewGuid(),
            userId: subscribedUser.Id,
     name: "Main Profile",
        profileTypeId: AdultProfileTypeId,
                avatarUrl: "/avatars/adult-1.png"
       ),
     new Profile(
        id: Guid.NewGuid(),
     userId: subscribedUser.Id,
         name: "Kids",
    profileTypeId: KidProfileTypeId,
         avatarUrl: "/avatars/kid-1.png"
         )
        };

        await context.Profiles.AddRangeAsync(profiles);
     await context.SaveChangesAsync();
    }
}
