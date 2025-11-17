using Google;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Repositories
{
    public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbContext context, ILogger<RefreshTokenRepository> logger) : base(context, logger) {}

        public async Task<RefreshToken?> GetByTokenAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            return await FirstOrDefaultAsync(
                rt => rt.Token == token,
                cancellationToken,
                rt => rt.User);
        }

        public async Task<RefreshToken?> GetActiveTokenAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            return await FirstOrDefaultAsync(
                rt => rt.Token == token
                   && !rt.IsRevoked
                   && rt.ExpiresAt > DateTime.UtcNow,
                cancellationToken,
                rt => rt.User,
                rt => rt.User.UserRoles);
        }

        public async Task<IEnumerable<RefreshToken>> GetUserTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await GetOrderedAsync(
                rt => rt.UserId == userId,
                rt => rt.CreatedAt,
                ascending: false,
                cancellationToken);
        }

        public async Task<IEnumerable<RefreshToken>> GetUserActiveTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await GetOrderedAsync(
                rt => rt.UserId == userId
                   && !rt.IsRevoked
                   && rt.ExpiresAt > DateTime.UtcNow,
                rt => rt.CreatedAt,
                ascending: false,
                cancellationToken);
        }

        public async Task<bool> HasActiveTokenAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await AnyAsync(
                rt => rt.UserId == userId
                   && !rt.IsRevoked
                   && rt.ExpiresAt > DateTime.UtcNow,
                cancellationToken);
        }

        public async Task RevokeUserTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var activeTokens = await FindAsync(
                rt => rt.UserId == userId && !rt.IsRevoked,
                cancellationToken);

            foreach (var token in activeTokens)
            {
                token.Revoke();
            }

            if (activeTokens.Any())
            {
                await UpdateRangeAsync(activeTokens, cancellationToken);
            }
        }

        public async Task RevokeTokenAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            var refreshToken = await GetByTokenAsync(token, cancellationToken);

            if (refreshToken != null && !refreshToken.IsRevoked)
            {
                refreshToken.Revoke();
                await UpdateAsync(refreshToken, cancellationToken);
            }
        }

        public async Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
        {
            var expiredTokens = await FindAsync(
                rt => rt.ExpiresAt < DateTime.UtcNow || rt.IsRevoked,
                cancellationToken);

            if (expiredTokens.Any())
            {
                await DeleteRangeAsync(expiredTokens, cancellationToken);
            }
        }
    }
}
