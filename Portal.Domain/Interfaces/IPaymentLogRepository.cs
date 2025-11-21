using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IPaymentLogRepository : IRepository<PaymentLog>
{
    Task<IEnumerable<PaymentLog>> GetUserPaymentLogsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PaymentLog?> GetBySessionIdAsync(string sessionId, CancellationToken cancellationToken = default);
    Task<PaymentLog?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentLog>> GetPendingPaymentLogsAsync(CancellationToken cancellationToken = default);
}
