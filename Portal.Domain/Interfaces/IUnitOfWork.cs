using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{

    //IRepository<OTP> OTPRepository { get; }
    //IRepository<User> UserRepository { get; }

    IOtpRepository OtpRepository { get; }
    IUserRepository UserRepository { get; }
    IRefreshTokenRepository RefreshTokenRepository { get; }
    ISubscriptionPlanRepository SubscriptionPlanRepository { get; } 
    IUserSubscriptionRepository UserSubscriptionRepository { get; } 
    IRepository<Role> RoleRepository { get; }
    IRepository<Todo> TodoRepository { get; }
    IRepository<Episode> EpisodeRepository { get; }
    IRepository<Product> ProductRepository { get; }
    IRepository<Content> ContentRepository { get; }
    IRepository<UserRole> UserRoleRepository { get; }
    IRepository<Category> CategoryRepository { get; }
    IRepository<ContentType> ContentTypeRepository { get; }
    IRepository<ContentView> ContentViewRepository { get; }
    IActivationTokenRepository ActivationTokenRepository { get; }
    IRepository<ContentCategory> ContentCategoryRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
