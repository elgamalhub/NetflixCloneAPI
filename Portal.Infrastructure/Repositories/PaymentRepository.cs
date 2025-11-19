using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(
        AppDbContext context,
        ILogger<PaymentRepository> logger) : base(context, logger) { }

    public async Task<IEnumerable<Payment>> GetUserPaymentsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await FindAsync(
p => p.UserId == userId,
    cancellationToken,
            p => p.PaymentType,
            p => p.SubscriptionPlan!);
    }

    public async Task<Payment?> GetByTransactionIdAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
    p => p.TransactionId == transactionId,
          cancellationToken,
     p => p.User,
       p => p.PaymentType);
    }

    public async Task<IEnumerable<Payment>> GetPendingPaymentsAsync(
  CancellationToken cancellationToken = default)
    {
        return await FindAsync(
   p => p.Status == "Pending",
   cancellationToken,
     p => p.User,
       p => p.PaymentType);
    }

    public async Task<IEnumerable<Payment>> GetCompletedPaymentsAsync(
        Guid userId,
   CancellationToken cancellationToken = default)
    {
        return await FindAsync(
      p => p.UserId == userId && p.Status == "Completed",
     cancellationToken,
            p => p.PaymentType,
p => p.SubscriptionPlan!);
    }
}
