using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IWalletPaymentRepository : IRepository<WalletPayment>
{
    Task<WalletPayment?> GetByPaymentIdAsync(Guid paymentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<WalletPayment>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
