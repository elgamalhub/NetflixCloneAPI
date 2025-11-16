using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces;

public interface IOtpRepository : IRepository<OTP>
{
    Task<OTP?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<OTP?> GetValidOTPAsync(string code, string purpose, CancellationToken cancellationToken = default);
    Task<IEnumerable<OTP>> GetUserOTPsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task InvalidateUserOTPsAsync(Guid userId, string purpose, CancellationToken cancellationToken = default);
    Task DeleteExpiredOTPsAsync(CancellationToken cancellationToken = default);
}