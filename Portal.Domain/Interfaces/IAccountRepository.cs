using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;


public interface IAccountRepository:IRepository<User>
{
    
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

   
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
}