using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Repositories
{
    public class AccountRepository : Repository<User>, IAccountRepository
    {

        public AccountRepository(
            AppDbContext context,
            ILogger<AccountRepository> logger)
            : base(context, logger) { }

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await FirstOrDefaultAsync(
                u => u.Email == email,
                cancellationToken,
                u=>u.Profiles);
        }

        
    }
}
