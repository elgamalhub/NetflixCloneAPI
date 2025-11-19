using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class PlanTypeRepository : Repository<PlanType>, IPlanTypeRepository
{
    public PlanTypeRepository(
        AppDbContext context,
  ILogger<PlanTypeRepository> logger) : base(context, logger) { }

    public async Task<PlanType?> GetByNameAsync(
        string name,
    CancellationToken cancellationToken = default)
    {
  return await FirstOrDefaultAsync(
    pt => pt.Name == name && pt.IsActive,
      cancellationToken);
    }

    public async Task<IEnumerable<PlanType>> GetActiveTypesAsync(
      CancellationToken cancellationToken = default)
    {
        return await FindAsync(
            pt => pt.IsActive,
   cancellationToken);
    }
}
