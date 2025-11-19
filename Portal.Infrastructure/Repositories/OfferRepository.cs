using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class OfferRepository : Repository<Offer>, IOfferRepository
{
    public OfferRepository(
     AppDbContext context,
   ILogger<OfferRepository> logger) : base(context, logger) { }

 public async Task<Offer?> GetByCodeAsync(
        string code,
      CancellationToken cancellationToken = default)
    {
      return await FirstOrDefaultAsync(
     o => o.Code == code,
            cancellationToken,
   o => o.SubscriptionPlan!);
    }

 public async Task<IEnumerable<Offer>> GetActiveOffersAsync(
        CancellationToken cancellationToken = default)
    {
        return await FindAsync(
     o => o.IsActive,
    cancellationToken,
       o => o.SubscriptionPlan!);
    }

public async Task<IEnumerable<Offer>> GetValidOffersAsync(
  CancellationToken cancellationToken = default)
    {
  var now = DateTime.UtcNow;
        return await FindAsync(
     o => o.IsActive 
   && o.StartDate <= now 
   && o.EndDate >= now
 && (!o.MaxUsageCount.HasValue || o.CurrentUsageCount < o.MaxUsageCount.Value),
       cancellationToken,
       o => o.SubscriptionPlan!);
    }

    public async Task<bool> IsOfferValidAsync(
        string code,
      CancellationToken cancellationToken = default)
    {
     var offer = await GetByCodeAsync(code, cancellationToken);
  return offer != null && offer.IsValid();
    }
}
