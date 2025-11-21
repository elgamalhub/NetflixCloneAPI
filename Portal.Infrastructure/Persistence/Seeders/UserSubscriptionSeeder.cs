using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Data.Seeders;

public static class UserSubscriptionSeeder
{
    // Use the same IDs from SeedData.cs
    private static readonly Guid SubscriberUser1Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"); // ahmedrooshdi@gmail.com
    private static readonly Guid SubscriberUser2Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"); // ahmedtalaat20011@gmail.com
    private static readonly Guid SubscriberUser3Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"); // ahmed.elgamal.dev22@gmail.com
    private static readonly Guid SubscriberUser4Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"); // azmyahmedbasuony@outlook.com
    public static async Task SeedAsync(AppDbContext context)
    {
        // Check if subscriptions already exist
        if (await context.UserSubscriptions.AnyAsync())
            return;

        // Get plans
        var basicPlan = await context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Name == "Basic");
        var standardPlan = await context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Name == "Standard");
        var premiumPlan = await context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Name == "Premium");

        if (basicPlan == null || standardPlan == null || premiumPlan == null)
        {
            // Plans not seeded yet, skip
            return;
        }

        // Get payment types
        var cashPaymentType = await context.Set<PaymentType>().FirstOrDefaultAsync(pt => pt.Name == "Cash");
        var cardPaymentType = await context.Set<PaymentType>().FirstOrDefaultAsync(pt => pt.Name == "Card");

        if (cashPaymentType == null || cardPaymentType == null)
        {
            // Payment types not seeded yet, skip
            return;
        }

        var now = DateTime.UtcNow;

        // Create subscriptions and payments
        var subscriptionsAndPayments = new List<(UserSubscription subscription, Payment payment)>
        {
            // User 1: ahmedrooshdi@gmail.com - Basic plan with Cash payment
            (
                new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser1Id,
                    SubscriptionPlanId = basicPlan.Id,
                    StartDate = now.AddDays(-30),
                    EndDate = now.AddDays(30),
                    IsActive = true,
                    Status = "Active",
                    CreatedAt = now.AddDays(-30)
                },
                new Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser1Id,
                    PaymentTypeId = cashPaymentType.Id,
                    UserCardId = null,
                    SubscriptionPlanId = basicPlan.Id,
                    OfferId = null,
                    TotalPrice = basicPlan.MonthlyPrice,
                    Currency = "EGP",
                    Status = "Completed",
                    TransactionId = $"CASH-{Guid.NewGuid()}",
                    PaymentMethod = "Cash",
                    CreatedAt = now.AddDays(-30),
                    CompletedAt = now.AddDays(-30)
                }
            ),

            // User 2: ahmedtalaat20011@gmail.com - Standard plan with Card payment
            (
                new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser2Id,
                    SubscriptionPlanId = standardPlan.Id,
                    StartDate = now.AddDays(-15),
                    EndDate = now.AddDays(15),
                    IsActive = true,
                    Status = "Active",
                    CreatedAt = now.AddDays(-15)
                },
                new Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser2Id,
                    PaymentTypeId = cardPaymentType.Id,
                    UserCardId = null, // Will be linked after card seeder runs
                    SubscriptionPlanId = standardPlan.Id,
                    OfferId = null,
                    TotalPrice = standardPlan.MonthlyPrice,
                    Currency = "EGP",
                    Status = "Completed",
                    TransactionId = $"CARD-{Guid.NewGuid()}",
                    PaymentMethod = "Visa ****4242",
                    PaymentGateway = "Stripe",
                    CreatedAt = now.AddDays(-15),
                    CompletedAt = now.AddDays(-15)
                }
            ),

            // User 4: azmyahmedbasuony@outlook.com - Premium plan with Card payment
            (
                new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser4Id,
                    SubscriptionPlanId = premiumPlan.Id,
                    StartDate = now.AddDays(-7),
                    EndDate = now.AddDays(23),
                    IsActive = true,
                    Status = "Active",
                    CreatedAt = now.AddDays(-7)
                },
                new Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser4Id,
                    PaymentTypeId = cardPaymentType.Id,
                    UserCardId = null, // Will be linked after card seeder runs
                    SubscriptionPlanId = premiumPlan.Id,
                    OfferId = null,
                    TotalPrice = premiumPlan.MonthlyPrice,
                    Currency = "EGP",
                    Status = "Completed",
                    TransactionId = $"CARD-{Guid.NewGuid()}",
                    PaymentMethod = "MasterCard ****5555",
                    PaymentGateway = "Stripe",
                    CreatedAt = now.AddDays(-7),
                    CompletedAt = now.AddDays(-7)
                }
            ),
              (
                new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser4Id,
                    SubscriptionPlanId = basicPlan.Id,
                    StartDate = now.AddDays(-30),
                    EndDate = now.AddDays(30),
                    IsActive = true,
                    Status = "Active",
                    CreatedAt = now.AddDays(-30)
                },
                new Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = SubscriberUser4Id,
                    PaymentTypeId = cashPaymentType.Id,
                    UserCardId = null,
                    SubscriptionPlanId = basicPlan.Id,
                    OfferId = null,
                    TotalPrice = basicPlan.MonthlyPrice,
                    Currency = "EGP",
                    Status = "Completed",
                    TransactionId = $"CASH-{Guid.NewGuid()}",
                    PaymentMethod = "Cash",
                    CreatedAt = now.AddDays(-30),
                    CompletedAt = now.AddDays(-30)
                }
            ),

        };

        // Add subscriptions
        await context.UserSubscriptions.AddRangeAsync(subscriptionsAndPayments.Select(x => x.subscription));
        
        // Add payments
        await context.Set<Payment>().AddRangeAsync(subscriptionsAndPayments.Select(x => x.payment));

        // Update users with current plan and onboarding status
        var user1 = await context.Users.FindAsync(SubscriberUser1Id);
        var user2 = await context.Users.FindAsync(SubscriberUser2Id);
        var user3 = await context.Users.FindAsync(SubscriberUser3Id);
        var user4 = await context.Users.FindAsync(SubscriberUser4Id);

        if (user1 != null)
        {
            user1.CurrentSubscriptionPlanId = basicPlan.Id;
            user1.HasCompletedOnboarding = true;
            user1.HasCompletedPayment = true; // Mark payment as completed
        }

        if (user2 != null)
        {
            user2.CurrentSubscriptionPlanId = standardPlan.Id;
            user2.HasCompletedOnboarding = true;
            user2.HasCompletedPayment = true; // Mark payment as completed
        }

        if (user3 != null)
        {
            user3.CurrentSubscriptionPlanId = premiumPlan.Id;
            user3.HasCompletedOnboarding = true;
            user3.HasCompletedPayment = true; // Mark payment as completed
        }
        if (user4 != null)
        {
            user4.CurrentSubscriptionPlanId = premiumPlan.Id;
            user4.HasCompletedOnboarding = true;
            user4.HasCompletedPayment = true; // Mark payment as completed
        }

        await context.SaveChangesAsync();
        
        Console.WriteLine("? Seeded UserSubscriptions and Payments for 3 subscriber users");
    }
}
