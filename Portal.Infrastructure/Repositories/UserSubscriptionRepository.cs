using Google;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Data;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class UserSubscriptionRepository : Repository<UserSubscription>, IUserSubscriptionRepository
{
    public UserSubscriptionRepository(
        AppDbContext context, 
        ILogger<UserSubscriptionRepository> logger) : base(context, logger) {}

    public async Task<UserSubscription?> GetActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            s => s.UserId == userId && s.IsActive && s.Status == "Active",
            cancellationToken,
            s => s.SubscriptionPlan);
    }

    public async Task<IEnumerable<UserSubscription>> GetUserSubscriptionHistoryAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await GetOrderedAsync(
            s => s.UserId == userId,
            s => s.CreatedAt,
            ascending: false,
            cancellationToken,
            s => s.SubscriptionPlan);
    }

    public async Task<bool> HasActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await AnyAsync(
            s => s.UserId == userId && s.IsActive && s.Status == "Active",
            cancellationToken);
    }
}