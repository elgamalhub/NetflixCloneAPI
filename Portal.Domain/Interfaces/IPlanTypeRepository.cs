using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IPlanTypeRepository : IRepository<PlanType>
{
    Task<PlanType?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<PlanType>> GetActiveTypesAsync(CancellationToken cancellationToken = default);
}
