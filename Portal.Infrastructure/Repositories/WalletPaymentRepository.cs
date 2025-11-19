using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class WalletPaymentRepository : Repository<WalletPayment>, IWalletPaymentRepository
{
    public WalletPaymentRepository(
        AppDbContext context,
        ILogger<WalletPaymentRepository> logger) : base(context, logger)
    {
    }

    public async Task<WalletPayment?> GetByPaymentIdAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(wp => wp.PaymentId == paymentId, cancellationToken);
    }

    public async Task<IEnumerable<WalletPayment>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await FindAsync(wp => wp.UserId == userId, cancellationToken);
    }
}
