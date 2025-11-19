using Portal.Domain.Entities;

namespace Portal.Domain.Interfaces;

public interface IUserRegistrationProgressRepository : IRepository<UserRegistrationProgress>
{
    Task<UserRegistrationProgress?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
