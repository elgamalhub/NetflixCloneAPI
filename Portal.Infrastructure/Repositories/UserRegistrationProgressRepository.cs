using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class UserRegistrationProgressRepository : Repository<UserRegistrationProgress>, IUserRegistrationProgressRepository
{
    public UserRegistrationProgressRepository(
        AppDbContext context,
        ILogger<UserRegistrationProgressRepository> logger) : base(context, logger)
    {
    }

    public async Task<UserRegistrationProgress?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(urp => urp.UserId == userId, cancellationToken);
    }
}
