using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
    public interface IActivationTokenRepository : IRepository<UserToken>
    {
        Task<UserToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<UserToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserToken>> GetUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> HasValidTokenAsync(Guid userId, CancellationToken cancellationToken = default);
        Task InvalidateUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
        Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}
