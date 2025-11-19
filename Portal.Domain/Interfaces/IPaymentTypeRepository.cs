using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IPaymentTypeRepository : IRepository<PaymentType>
{
    Task<PaymentType?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
Task<IEnumerable<PaymentType>> GetActiveTypesAsync(CancellationToken cancellationToken = default);
}
