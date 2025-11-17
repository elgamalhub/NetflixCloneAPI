using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {   
        public UserRepository(AppDbContext context, ILogger<UserRepository> userLogger) : base(context, userLogger) {}

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                email = email.Trim().ToLowerInvariant();

                return await AnyAsync(u => u.Email == email, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if email exists: {Email}", email);
                throw;
            }
        }

        public async Task<IEnumerable<User>> GetActivatedUsersAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await FindAsync(
                    u => u.IsEmailVerified,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activated users");
                throw;
            }
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return null;

                email = email.Trim().ToLowerInvariant();

                return await FirstOrDefaultAsync(
                    u => u.Email == email,
                    cancellationToken,
                    u => u.UserRoles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email: {Email}", email);
                throw;
            }
        }

        public async Task<IEnumerable<User>> GetPendingActivationUsersAsync(CancellationToken cancellationToken = default)
        {
            {
                try
                {
                    return await FindAsync(
                        u => !u.IsEmailVerified,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting pending activation users");
                    throw;
                }
            }
        }
    }
}
