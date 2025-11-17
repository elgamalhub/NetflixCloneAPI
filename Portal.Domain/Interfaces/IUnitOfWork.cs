using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    // Custom repositories (prefer these if available)
    IOtpRepository OtpRepository { get; }
    IUserRepository UserRepository { get; }
    IRefreshTokenRepository RefreshTokenRepository { get; }
    ISubscriptionPlanRepository SubscriptionPlanRepository { get; }
    IUserSubscriptionRepository UserSubscriptionRepository { get; }
    IActivationTokenRepository ActivationTokenRepository { get; }
    IProfileRepository ProfileRepository { get; }
    IProfileTypeRepository ProfileTypeRepository { get; }

    // Generic repositories (for entities without custom repos)
    IRepository<Role> RoleRepository { get; }
    IRepository<Todo> TodoRepository { get; }
    IRepository<Episode> EpisodeRepository { get; }
    IRepository<Product> ProductRepository { get; }
    IRepository<Content> ContentRepository { get; }
    IRepository<UserRole> UserRoleRepository { get; }
    IRepository<Category> CategoryRepository { get; }
    IRepository<ContentType> ContentTypeRepository { get; }
    IRepository<ContentView> ContentViewRepository { get; }
    IRepository<ContentCategory> ContentCategoryRepository { get; }
    IRepository<Emotion> EmotionRepository { get; }
    IRepository<ContentUserReaction> ContentUserReactionRepository { get; }
    IRepository<UserList> UserListRepository { get; }
    IRepository<UserListItem> UserListItemRepository { get; }

    // Transaction and save methods
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
