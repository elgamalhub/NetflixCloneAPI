using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories
{
    public class OtpRepository : Repository<OTP>, IOtpRepository
    {
        public OtpRepository(
            AppDbContext context,
            ILogger<OtpRepository> otpLogger)
            : base(context, otpLogger)
        {
        }

        public async Task<OTP?> GetByCodeAsync(
            string code,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                    return null;

                return await FirstOrDefaultAsync(
                    o => o.Code == code,
                    cancellationToken,
                    o => o.User);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting OTP by code");
                throw;
            }
        }

        public async Task<OTP?> GetValidOTPAsync(
            string code,
            string purpose,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                    return null;

                var now = DateTime.UtcNow;

                return await FirstOrDefaultAsync(
                    o => o.Code == code
                         && o.Purpose == purpose
                         && !o.IsUsed
                         && o.ExpiryDate > now,
                    cancellationToken,
                    o => o.User);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting valid OTP");
                throw;
            }
        }

        public async Task<IEnumerable<OTP>> GetUserOTPsAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await FindAsync(
                    o => o.UserId == userId,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user OTPs for UserId: {UserId}", userId);
                throw;
            }
        }

        public async Task InvalidateUserOTPsAsync(
            Guid userId,
            string purpose,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var otps = await FindAsync(
                    o => o.UserId == userId
                         && o.Purpose == purpose
                         && !o.IsUsed,
                    cancellationToken);

                var otpList = otps.ToList();

                if (otpList.Any())
                {
                    foreach (var otp in otpList)
                    {
                        otp.MarkAsUsed();
                    }

                    await UpdateRangeAsync(otpList, cancellationToken);

                    _logger.LogInformation(
                        "Invalidated {Count} OTPs for user {UserId}",
                        otpList.Count,
                        userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating OTPs for UserId: {UserId}", userId);
                throw;
            }
        }

        public async Task DeleteExpiredOTPsAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var expiredOTPs = await FindAsync(
                    o => o.ExpiryDate < now,
                    cancellationToken);

                var otpList = expiredOTPs.ToList();

                if (otpList.Any())
                {
                    await DeleteRangeAsync(otpList, cancellationToken);
                    _logger.LogInformation("Deleted {Count} expired OTPs", otpList.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting expired OTPs");
                throw;
            }
        }
    }
}


