using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IProfileTypeRepository : IRepository<ProfileType>
{
    Task<ProfileType?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}
