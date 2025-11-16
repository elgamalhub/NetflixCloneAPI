using System;
using System.Threading;
using System.Threading.Tasks;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;

namespace Portal.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
 IRepository<Product> ProductRepository { get; }
 IRepository<User> UserRepository { get; }
 IRepository<Role> RoleRepository { get; }
 IRepository<UserRole> UserRoleRepository { get; }
 IRepository<OTP> OTPRepository { get; }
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
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
