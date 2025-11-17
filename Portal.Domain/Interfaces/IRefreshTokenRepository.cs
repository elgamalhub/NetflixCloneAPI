using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken>
    {
        // Get token operations
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

        Task<RefreshToken?> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default);

        Task<IEnumerable<RefreshToken>> GetUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<RefreshToken>> GetUserActiveTokensAsync(Guid userId, CancellationToken cancellationToken = default);

        // Check operations
        Task<bool> HasActiveTokenAsync(Guid userId, CancellationToken cancellationToken = default);

        // Revoke operations
        Task RevokeUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);

        Task RevokeTokenAsync(string token, CancellationToken cancellationToken = default);

        // Cleanup
        Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}
