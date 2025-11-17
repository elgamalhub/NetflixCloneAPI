using Google;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Data;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class SubscriptionPlanRepository : Repository<SubscriptionPlan>, ISubscriptionPlanRepository
{
    public SubscriptionPlanRepository(
        AppDbContext context, 
        ILogger<SubscriptionPlanRepository> logger) : base(context, logger) {}

    public async Task<IEnumerable<SubscriptionPlan>> GetActivePlansAsync(
        CancellationToken cancellationToken = default)
    {
        return await FindAsync(p => p.IsActive, cancellationToken);
    }

    public async Task<SubscriptionPlan?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
    }
}