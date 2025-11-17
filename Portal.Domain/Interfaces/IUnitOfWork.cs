using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
 // Generic repositories
 IRepository<Product> ProductRepository { get; }
 IRepository<Role> RoleRepository { get; }
 IRepository<UserRole> UserRoleRepository { get; }
 IRepository<RefreshToken> RefreshTokenRepository { get; }
 IRepository<Todo> TodoRepository { get; }
 IRepository<Content> ContentRepository { get; }
 IRepository<Category> CategoryRepository { get; }
 IRepository<ContentType> ContentTypeRepository { get; }
 IRepository<ContentCategory> ContentCategoryRepository { get; }
 IRepository<ContentView> ContentViewRepository { get; }
 IRepository<Episode> EpisodeRepository { get; }
 IRepository<Emotion> EmotionRepository { get; }
 IRepository<ContentUserReaction> ContentUserReactionRepository { get; }
 IRepository<UserList> UserListRepository { get; }
 IRepository<UserListItem> UserListItemRepository { get; }

 // Custom repositories
 IOtpRepository OtpRepository { get; }
 IUserRepository UserRepository { get; }
 IActivationTokenRepository ActivationTokenRepository { get; }

 // Transaction and save methods
 Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
 Task BeginTransactionAsync(CancellationToken cancellationToken = default);
 Task CommitTransactionAsync(CancellationToken cancellationToken = default);
 Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
