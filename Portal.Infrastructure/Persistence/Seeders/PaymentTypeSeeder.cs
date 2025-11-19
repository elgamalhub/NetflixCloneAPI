using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Data.Seeders;

public static class PaymentTypeSeeder
{
 public static async Task SeedAsync(AppDbContext context)
    {
   // Check if payment types already exist
   if (await context.Set<PaymentType>().AnyAsync())
    return;

        var paymentTypes = new List<PaymentType>
   {
       new PaymentType
  {
             Id = Guid.NewGuid(),
   Name = "Cash",
     DisplayNameEn = "Cash",
   DisplayNameAr = "????",
   DescriptionEn = "Pay with cash on delivery or at branch",
       DescriptionAr = "????? ????? ??? ??????? ?? ?? ?????",
  IsActive = true,
CreatedAt = DateTime.UtcNow
 },
   new PaymentType
   {
  Id = Guid.NewGuid(),
              Name = "Card",
   DisplayNameEn = "Credit/Debit Card",
   DisplayNameAr = "????? ??????/???",
  DescriptionEn = "Pay securely with Visa, MasterCard, or American Express",
   DescriptionAr = "???? ????? ???????? Visa ?? MasterCard ?? American Express",
    IsActive = true,
 CreatedAt = DateTime.UtcNow
       },
            new PaymentType
       {
     Id = Guid.NewGuid(),
     Name = "Wallet",
   DisplayNameEn = "Digital Wallet",
  DisplayNameAr = "????? ?????",
 DescriptionEn = "Pay using Fawry, Vodafone Cash, or other e-wallets",
 DescriptionAr = "???? ???????? ???? ?? ??????? ??? ?? ????? ????????? ????",
       IsActive = true,
CreatedAt = DateTime.UtcNow
    }
        };

await context.Set<PaymentType>().AddRangeAsync(paymentTypes);
  await context.SaveChangesAsync();
    }
}
