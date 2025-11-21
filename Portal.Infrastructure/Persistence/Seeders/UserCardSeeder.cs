using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Data.Seeders;

public static class UserCardSeeder
{
    // Use the same IDs from SeedData.cs - subscribers who paid with card
    private static readonly Guid SubscriberUser2Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"); // ahmedtalaat20011@gmail.com
    private static readonly Guid SubscriberUser3Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"); // ahmed.elgamal.dev22@gmail.com
    private static readonly Guid SubscriberUser4Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"); // azmyahmedbasuony@outlook.com

    public static async Task SeedAsync(AppDbContext context)
    {
        // Check if cards already exist
        if (await context.UserCards.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var cards = new List<UserCard>
        {
  // Card for User 2 (ahmedtalaat20011@gmail.com - Standard plan subscriber)
     new UserCard
    {
    Id = Guid.NewGuid(),
   UserId = SubscriberUser2Id,
   CardHolderName = "Ahmed Talaat",
    Last4Digits = "4242",
    Brand = "Visa",
      ExpiryMonth = 12,
   ExpiryYear = 2026,
     Token = $"tok_visa_{Guid.NewGuid():N}", // Simulated Stripe token
              PaymentGateway = "Stripe",
         IsDefault = true,
     IsActive = true,
          CreatedAt = now.AddDays(-15),
    BillingAddressLine1 = "123 Tahrir Street",
  City = "Cairo",
              State = "Cairo Governorate",
    ZipCode = "11511",
  Country = "Egypt"
   },

            // Card for User 3 (ahmed.elgamal.dev22@gmail.com - Premium plan subscriber)
  new UserCard
   {
    Id = Guid.NewGuid(),
      UserId = SubscriberUser3Id,
      CardHolderName = "Ahmed Elgamal",
  Last4Digits = "5555",
     Brand = "MasterCard",
          ExpiryMonth = 8,
     ExpiryYear = 2027,
    Token = $"tok_mastercard_{Guid.NewGuid():N}", // Simulated Stripe token
 PaymentGateway = "Stripe",
     IsDefault = true,
 IsActive = true,
      CreatedAt = now.AddDays(-7),
          BillingAddressLine1 = "456 Mohandessin Road",
    City = "Giza",
          State = "Giza Governorate",
       ZipCode = "12411",
    Country = "Egypt"
},

       // Additional card for User 2 (not default)
  new UserCard
   {
       Id = Guid.NewGuid(),
      UserId = SubscriberUser2Id,
      CardHolderName = "Ahmed Talaat",
     Last4Digits = "1234",
      Brand = "American Express",
         ExpiryMonth = 3,
        ExpiryYear = 2025,
   Token = $"tok_amex_{Guid.NewGuid():N}",
  PaymentGateway = "Stripe",
   IsDefault = false,
      IsActive = true,
      CreatedAt = now.AddDays(-10),
 BillingAddressLine1 = "123 Tahrir Street",
     City = "Cairo",
    State = "Cairo Governorate",
       ZipCode = "11511",
       Country = "Egypt"
     },
  //////////////////azmy
    new UserCard
   {
       Id = Guid.NewGuid(),
      UserId = SubscriberUser4Id,
      CardHolderName = "Azmy Ahmed",
     Last4Digits = "1234",
      Brand = "American Express",
         ExpiryMonth = 3,
        ExpiryYear = 2025,
   Token = $"tok_amex_{Guid.NewGuid():N}",
  PaymentGateway = "Stripe",
   IsDefault = false,
      IsActive = true,
      CreatedAt = now.AddDays(-10),
 BillingAddressLine1 = "123 Tahrir Street",
     City = "Cairo",
    State = "Cairo Governorate",
       ZipCode = "11511",
       Country = "Egypt"
     },

 };

        await context.UserCards.AddRangeAsync(cards);

        // Update payments to link to cards
        var user2Payments = await context.Set<Payment>()
            .Where(p => p.UserId == SubscriberUser2Id && p.PaymentMethod!.Contains("Visa"))
  .ToListAsync();
  
   var user3Payments = await context.Set<Payment>()
 .Where(p => p.UserId == SubscriberUser3Id && p.PaymentMethod!.Contains("MasterCard"))
  .ToListAsync();

        var user2Card = cards.First(c => c.UserId == SubscriberUser2Id && c.Brand == "Visa");
        var user3Card = cards.First(c => c.UserId == SubscriberUser3Id && c.Brand == "MasterCard");

      foreach (var payment in user2Payments)
        {
  payment.UserCardId = user2Card.Id;
    }

      foreach (var payment in user3Payments)
        {
        payment.UserCardId = user3Card.Id;
        }

        await context.SaveChangesAsync();
        
        Console.WriteLine("? Seeded UserCards for 2 subscriber users (3 cards total)");
    }
}
