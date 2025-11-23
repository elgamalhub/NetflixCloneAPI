using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace Portal.Infrastructure.Repositories;

public class PromoCodeRepository : Repository<PromoCode>, IPromoCodeRepository
{
 public PromoCodeRepository(AppDbContext context, ILogger<PromoCodeRepository> logger) : base(context, logger) { }
}

public class UserPromoCodeRepository : Repository<UserPromoCode>, IUserPromoCodeRepository
{
 public UserPromoCodeRepository(AppDbContext context, ILogger<UserPromoCodeRepository> logger) : base(context, logger) { }
}
