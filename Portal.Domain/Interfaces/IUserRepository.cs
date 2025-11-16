using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task<IEnumerable<User>> GetActivatedUsersAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<User>> GetPendingActivationUsersAsync(CancellationToken cancellationToken = default);
    }
}
