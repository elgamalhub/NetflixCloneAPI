using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class PaymentLogRepository : Repository<PaymentLog>, IPaymentLogRepository
{
    public PaymentLogRepository(
        AppDbContext context,
        ILogger<PaymentLogRepository> logger) : base(context, logger) { }

    public async Task<IEnumerable<PaymentLog>> GetUserPaymentLogsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await FindAsync(
            p => p.UserId == userId,
            cancellationToken,
            p => p.Payment!,
            p => p.SubscriptionPlan!,
            p => p.Offer!);
    }

    public async Task<PaymentLog?> GetBySessionIdAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            p => p.SessionId == sessionId,
            cancellationToken,
            p => p.User,
            p => p.Payment!,
            p => p.SubscriptionPlan!);
    }

    public async Task<PaymentLog?> GetByTransactionIdAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            p => p.TransactionId == transactionId,
            cancellationToken,
            p => p.User,
            p => p.Payment!);
    }

    public async Task<IEnumerable<PaymentLog>> GetPendingPaymentLogsAsync(
        CancellationToken cancellationToken = default)
    {
        return await FindAsync(
            p => p.Status == "Initiated" || p.Status == "Processing",
            cancellationToken,
            p => p.User,
            p => p.SubscriptionPlan!);
    }
}
