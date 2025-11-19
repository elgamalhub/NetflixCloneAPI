using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Data.Seeders;

public static class PlanTypeSeeder
{
    public static async Task SeedAsync(AppDbContext context)
  {
        // Check if plan types already exist
        if (await context.Set<PlanType>().AnyAsync())
         return;

        var planTypes = new List<PlanType>
   {
            new PlanType
     {
 Id = Guid.NewGuid(),
        Name = "Basic",
  DisplayNameEn = "Basic",
 DisplayNameAr = "?????",
 DescriptionEn = "Good video quality in HD (720p). Watch on any phone, tablet, computer or TV.",
   DescriptionAr = "???? ????? ???? ???? ????? (720 ????). ???? ??? ?? ???? ?? ???? ???? ?? ??????? ?? ???????.",
   DisplayOrder = 1,
   IsActive = true,
          CreatedAt = DateTime.UtcNow
  },
  new PlanType
      {
     Id = Guid.NewGuid(),
   Name = "Standard",
    DisplayNameEn = "Standard",
    DisplayNameAr = "?????",
 DescriptionEn = "Great video quality in Full HD (1080p). Watch on 2 devices at the same time.",
  DescriptionAr = "???? ????? ????? ???? Full HD (1080 ????). ???? ??? ?????? ?? ??? ?????.",
         DisplayOrder = 2,
   IsActive = true,
         CreatedAt = DateTime.UtcNow
         },
            new PlanType
     {
         Id = Guid.NewGuid(),
    Name = "Premium",
  DisplayNameEn = "Premium",
    DisplayNameAr = "????",
       DescriptionEn = "Best video quality in Ultra HD (4K) + HDR. Watch on 4 devices at the same time.",
 DescriptionAr = "???? ???? ????? ???? Ultra HD (4K) + HDR. ???? ??? 4 ????? ?? ??? ?????.",
      DisplayOrder = 3,
   IsActive = true,
  CreatedAt = DateTime.UtcNow
        }
    };

await context.Set<PlanType>().AddRangeAsync(planTypes);
    await context.SaveChangesAsync();
    }
}
