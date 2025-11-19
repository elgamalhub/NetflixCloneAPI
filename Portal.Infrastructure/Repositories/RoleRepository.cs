using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Portal.Infrastructure.Repositories;

public class RoleRepository : Repository<Role>, IRoleRepository
{

    public RoleRepository(
        AppDbContext context, 
        ILogger<RoleRepository> logger) : base(context, logger) {}

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
    }
}
