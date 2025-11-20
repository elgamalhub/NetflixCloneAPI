using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetUserPaymentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetPendingPaymentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetCompletedPaymentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Payment?> GetLatestCompletedPaymentAsync(
       Guid userId,
       CancellationToken cancellationToken = default);
}
