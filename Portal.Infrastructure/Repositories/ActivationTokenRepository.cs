using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Repositories
{
    public class ActivationTokenRepository : Repository<UserActivationToken>, IActivationTokenRepository
    {
        public ActivationTokenRepository(
            AppDbContext context,
            ILogger<ActivationTokenRepository> logger)
            : base(context, logger)
        {
        }

        // ===================================================================
        // GetByTokenAsync - Get token by string value
        // ===================================================================
        public async Task<UserActivationToken?> GetByTokenAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogWarning("GetByTokenAsync called with null or empty token");
                    return null;
                }

                _logger.LogDebug("Searching for activation token");

                // Use base repository method with includes
                return await FirstOrDefaultAsync(
                    t => t.Token == token,
                    cancellationToken,
                    t => t.User); // Include User navigation property
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activation token by token string");
                throw;
            }
        }

        // ===================================================================
        // GetValidTokenAsync - Get token only if valid (not used, not expired)
        // ===================================================================
        public async Task<UserActivationToken?> GetValidTokenAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogWarning("GetValidTokenAsync called with null or empty token");
                    return null;
                }

                var now = DateTime.UtcNow;

                _logger.LogDebug("Searching for valid activation token (not used, not expired)");

                // Use base repository method with complex predicate
                var validToken = await FirstOrDefaultAsync(
                    t => t.Token == token
                         && !t.IsUsed
                         && t.ExpiresAt > now,
                    cancellationToken,
                    t => t.User);

                if (validToken == null)
                {
                    _logger.LogWarning("No valid activation token found");
                }
                else
                {
                    _logger.LogInformation(
                        "Valid token found: TokenId={TokenId}, UserId={UserId}, ExpiresAt={ExpiresAt}",
                        validToken.Id,
                        validToken.UserId,
                        validToken.ExpiresAt);
                }

                return validToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting valid activation token");
                throw;
            }
        }

        // ===================================================================
        // GetUserTokensAsync - Get all tokens for a specific user
        // ===================================================================
        public async Task<IEnumerable<UserActivationToken>> GetUserTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Getting all tokens for user: {UserId}", userId);

                // Use base repository method with ordering
                return await GetOrderedAsync(
                    t => t.UserId == userId,
                    t => t.CreatedAt,
                    ascending: false, // Most recent first
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tokens for user: {UserId}", userId);
                throw;
            }
        }

        // ===================================================================
        // HasValidTokenAsync - Check if user has any valid token
        // ===================================================================
        public async Task<bool> HasValidTokenAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;

                _logger.LogDebug("Checking if user {UserId} has valid tokens", userId);

                // Use base repository AnyAsync method
                return await AnyAsync(
                    t => t.UserId == userId
                         && !t.IsUsed
                         && t.ExpiresAt > now,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking for valid tokens for user: {UserId}", userId);
                throw;
            }
        }

        // ===================================================================
        // InvalidateUserTokensAsync - Mark all user tokens as used
        // ===================================================================
        public async Task InvalidateUserTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Invalidating all tokens for user: {UserId}", userId);

                // Find all unused tokens for the user
                var tokens = await FindAsync(
                    t => t.UserId == userId && !t.IsUsed,
                    cancellationToken);

                var tokenList = tokens.ToList();

                if (tokenList.Any())
                {
                    // Mark each token as used
                    foreach (var token in tokenList)
                    {
                        token.IsUsed = true;
                        token.UsedAt = DateTime.UtcNow;
                    }

                    // Use base repository update range
                    await UpdateRangeAsync(tokenList, cancellationToken);

                    _logger.LogInformation(
                        "Invalidated {Count} tokens for user {UserId}",
                        tokenList.Count,
                        userId);
                }
                else
                {
                    _logger.LogDebug("No active tokens found for user {UserId}", userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating tokens for user: {UserId}", userId);
                throw;
            }
        }

        // ===================================================================
        // DeleteExpiredTokensAsync - Clean up expired tokens
        // ===================================================================
        public async Task DeleteExpiredTokensAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;

                _logger.LogDebug("Deleting expired activation tokens");

                // Find all expired tokens
                var expiredTokens = await FindAsync(
                    t => t.ExpiresAt < now,
                    cancellationToken);

                var tokenList = expiredTokens.ToList();

                if (tokenList.Any())
                {
                    // Use base repository delete range
                    await DeleteRangeAsync(tokenList, cancellationToken);

                    _logger.LogInformation(
                        "Deleted {Count} expired activation tokens",
                        tokenList.Count);
                }
                else
                {
                    _logger.LogDebug("No expired tokens found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting expired tokens");
                throw;
            }
        }
    }
}
