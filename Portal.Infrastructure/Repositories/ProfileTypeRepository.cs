using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class ProfileTypeRepository : Repository<ProfileType>, IProfileTypeRepository
{
 public ProfileTypeRepository(
  AppDbContext context,
      ILogger<ProfileTypeRepository> logger) : base(context, logger) {}

    public async Task<ProfileType?> GetByNameAsync(
    string name,
        CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
        pt => pt.Name == name && pt.IsActive,
            cancellationToken);
    }
}
