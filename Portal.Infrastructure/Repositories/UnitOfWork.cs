using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IRepository<Product> ProductRepository { get; }
    public IRepository<User> UserRepository { get; }
    public IRepository<Role> RoleRepository { get; }
    public IRepository<UserRole> UserRoleRepository { get; }
    public IRepository<OTP> OTPRepository { get; }
    public IRepository<RefreshToken> RefreshTokenRepository { get; }
    public IRepository<Todo> TodoRepository { get; }
    public IRepository<Content> ContentRepository { get; }
    public IRepository<Category> CategoryRepository { get; }
    public IRepository<ContentType> ContentTypeRepository { get; }
    public IRepository<ContentCategory> ContentCategoryRepository { get; }
    public IRepository<ContentView> ContentViewRepository { get; }
    public IRepository<Episode> EpisodeRepository { get; }
    public IRepository<Emotion> EmotionRepository { get; }
    public IRepository<ContentUserReaction> ContentUserReactionRepository { get; }
    public IRepository<UserList> UserListRepository { get; }
    public IRepository<UserListItem> UserListItemRepository { get; }



    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        ProductRepository = new Repository<Product>(_context);
        UserRepository = new Repository<User>(_context);
        RoleRepository = new Repository<Role>(_context);
        UserRoleRepository = new Repository<UserRole>(_context);
        OTPRepository = new Repository<OTP>(_context);
        RefreshTokenRepository = new Repository<RefreshToken>(_context);
        TodoRepository = new Repository<Todo>(_context);
        ContentRepository = new Repository<Content>(_context);
        CategoryRepository = new Repository<Category>(_context);
        ContentTypeRepository = new Repository<ContentType>(_context);
        ContentCategoryRepository = new Repository<ContentCategory>(_context);
        ContentViewRepository = new Repository<ContentView>(_context);
        EpisodeRepository = new Repository<Episode>(_context);
        EmotionRepository = new Repository<Emotion>(_context);
        ContentUserReactionRepository = new Repository<ContentUserReaction>(_context);
        UserListRepository = new Repository<UserList>(_context);
        UserListItemRepository = new Repository<UserListItem>(_context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
