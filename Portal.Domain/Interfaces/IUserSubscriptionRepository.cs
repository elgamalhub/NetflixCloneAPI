using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IUserSubscriptionRepository : IRepository<UserSubscription>
{
    Task<UserSubscription?> GetActiveSubscriptionAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserSubscription>> GetUserSubscriptionHistoryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveSubscriptionAsync(Guid userId, CancellationToken cancellationToken = default);
}