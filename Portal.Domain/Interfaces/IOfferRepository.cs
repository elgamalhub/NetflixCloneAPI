using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IOfferRepository : IRepository<Offer>
{
    Task<Offer?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<Offer>> GetActiveOffersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Offer>> GetValidOffersAsync(CancellationToken cancellationToken = default);
    Task<bool> IsOfferValidAsync(string code, CancellationToken cancellationToken = default);
}
