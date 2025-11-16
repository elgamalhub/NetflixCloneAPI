using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
    public interface IActivationTokenRepository : IRepository<UserActivationToken>
    {
        Task<UserActivationToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<UserActivationToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserActivationToken>> GetUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> HasValidTokenAsync(Guid userId, CancellationToken cancellationToken = default);
        Task InvalidateUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
        Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}
