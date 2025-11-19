using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class UserCardRepository : Repository<UserCard>, IUserCardRepository
{
    public UserCardRepository(
        AppDbContext context,
     ILogger<UserCardRepository> logger) : base(context, logger) { }

    public async Task<IEnumerable<UserCard>> GetUserCardsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
      return await FindAsync(
      uc => uc.UserId == userId && uc.IsActive && !uc.IsExpired,
   cancellationToken);
    }

    public async Task<UserCard?> GetDefaultCardAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            uc => uc.UserId == userId && uc.IsDefault && uc.IsActive,
         cancellationToken);
    }

    public async Task<IEnumerable<UserCard>> GetActiveCardsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
   return await FindAsync(
    uc => uc.UserId == userId && uc.IsActive,
 cancellationToken);
    }

    public async Task UnmarkAllDefaultCardsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var cards = await GetActiveCardsAsync(userId, cancellationToken);
        foreach (var card in cards)
      {
       if (card.IsDefault)
            {
       card.UnmarkAsDefault();
      }
        }
    }
}
