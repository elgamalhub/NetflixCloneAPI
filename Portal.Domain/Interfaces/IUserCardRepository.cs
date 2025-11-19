using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IUserCardRepository : IRepository<UserCard>
{
    Task<IEnumerable<UserCard>> GetUserCardsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserCard?> GetDefaultCardAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserCard>> GetActiveCardsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UnmarkAllDefaultCardsAsync(Guid userId, CancellationToken cancellationToken = default);
}
