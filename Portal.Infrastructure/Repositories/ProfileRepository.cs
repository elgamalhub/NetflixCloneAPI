using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class ProfileRepository : Repository<Profile>, IProfileRepository
{
    public ProfileRepository(
        AppDbContext context,
      ILogger<ProfileRepository> logger) : base(context, logger) {}

  public async Task<IEnumerable<Profile>> GetUserProfilesAsync(
  Guid userId,
CancellationToken cancellationToken = default)
    {
        return await FindAsync(
         p => p.UserId == userId && p.IsActive,
       cancellationToken,
       p => p.ProfileType);
    }

    public async Task<Profile?> GetProfileWithTypeAsync(
        Guid profileId,
   CancellationToken cancellationToken = default)
    {
    return await FirstOrDefaultAsync(
          p => p.Id == profileId,
  cancellationToken,
            p => p.ProfileType,
            p => p.User);
    }

    public async Task<int> GetUserProfileCountAsync(
        Guid userId,
      CancellationToken cancellationToken = default)
    {
        return await CountAsync(
 p => p.UserId == userId && p.IsActive,
 cancellationToken);
    }
}
