using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IProfileRepository : IRepository<Profile>
{
    Task<IEnumerable<Profile>> GetUserProfilesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Profile?> GetProfileWithTypeAsync(Guid profileId, CancellationToken cancellationToken = default);
    Task<int> GetUserProfileCountAsync(Guid userId, CancellationToken cancellationToken = default);
}
