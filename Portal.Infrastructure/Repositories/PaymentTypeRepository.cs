using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class PaymentTypeRepository : Repository<PaymentType>, IPaymentTypeRepository
{
    public PaymentTypeRepository(
        AppDbContext context,
      ILogger<PaymentTypeRepository> logger) : base(context, logger) { }

    public async Task<PaymentType?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
     return await FirstOrDefaultAsync(
            pt => pt.Name == name && pt.IsActive,
      cancellationToken);
    }

    public async Task<IEnumerable<PaymentType>> GetActiveTypesAsync(
    CancellationToken cancellationToken = default)
    {
        return await FindAsync(
            pt => pt.IsActive,
    cancellationToken);
    }
}
