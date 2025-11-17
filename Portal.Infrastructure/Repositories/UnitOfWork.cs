using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;

namespace Portal.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;
    private IDbContextTransaction? _transaction;

    // Custom repository backing fields
    private IUserRepository? _userRepository;
    private IActivationTokenRepository? _activationTokenRepository;
    private IOtpRepository? _otpRepository;
    private IRefreshTokenRepository? _refreshTokenRepository;
    private ISubscriptionPlanRepository? _subscriptionPlanRepository;
    private IUserSubscriptionRepository? _userSubscriptionRepository;
    private IProfileRepository? _profileRepository;
    private IProfileTypeRepository? _profileTypeRepository;

    // Generic repositories
    public IRepository<Product> ProductRepository { get; }
    public IRepository<Role> RoleRepository { get; }
    public IRepository<UserRole> UserRoleRepository { get; }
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

    // Logger fields for generic repositories
    private readonly ILogger<Repository<Product>> _productLogger;
    private readonly ILogger<Repository<Role>> _roleLogger;
    private readonly ILogger<Repository<UserRole>> _userRoleLogger;
    private readonly ILogger<Repository<RefreshToken>> _refreshTokenLogger;
    private readonly ILogger<Repository<Todo>> _todoLogger;
    private readonly ILogger<Repository<Content>> _contentLogger;
    private readonly ILogger<Repository<Category>> _categoryLogger;
    private readonly ILogger<Repository<ContentType>> _contentTypeLogger;
    private readonly ILogger<Repository<ContentCategory>> _contentCategoryLogger;
    private readonly ILogger<Repository<ContentView>> _contentViewLogger;
    private readonly ILogger<Repository<Episode>> _episodeLogger;
    private readonly ILogger<Repository<Emotion>> _emotionLogger;
    private readonly ILogger<Repository<ContentUserReaction>> _contentUserReactionLogger;
    private readonly ILogger<Repository<UserList>> _userListLogger;
    private readonly ILogger<Repository<UserListItem>> _userListItemLogger;

    // Logger fields for custom repositories
    private readonly ILogger<UserRepository> _userLogger;
    private readonly ILogger<ActivationTokenRepository> _tokenLogger;
    private readonly ILogger<OtpRepository> _otpLogger;
    private readonly ILogger<RefreshTokenRepository> _customRefreshTokenLogger;
    private readonly ILogger<SubscriptionPlanRepository> _subscriptionPlanLogger;
    private readonly ILogger<UserSubscriptionRepository> _userSubscriptionLogger;
    private readonly ILogger<ProfileRepository> _profileLogger;
    private readonly ILogger<ProfileTypeRepository> _profileTypeLogger;

    public UnitOfWork(
        AppDbContext context,
        ILogger<UnitOfWork> logger,
        ILogger<UserRepository> userLogger,
        ILogger<ActivationTokenRepository> tokenLogger,
        ILogger<OtpRepository> otpLogger,
        ILogger<Repository<Product>> productLogger,
        ILogger<Repository<Role>> roleLogger,
        ILogger<Repository<UserRole>> userRoleLogger,
        ILogger<Repository<RefreshToken>> refreshTokenLogger,
        ILogger<Repository<Todo>> todoLogger,
        ILogger<Repository<Content>> contentLogger,
        ILogger<Repository<Category>> categoryLogger,
        ILogger<Repository<ContentType>> contentTypeLogger,
        ILogger<Repository<ContentCategory>> contentCategoryLogger,
        ILogger<Repository<ContentView>> contentViewLogger,
        ILogger<Repository<Episode>> episodeLogger,
        ILogger<Repository<Emotion>> emotionLogger,
        ILogger<Repository<ContentUserReaction>> contentUserReactionLogger,
        ILogger<Repository<UserList>> userListLogger,
        ILogger<Repository<UserListItem>> userListItemLogger,
        ILogger<RefreshTokenRepository> customRefreshTokenLogger,
        ILogger<SubscriptionPlanRepository> subscriptionPlanLogger,
        ILogger<UserSubscriptionRepository> userSubscriptionLogger,
        ILogger<ProfileRepository> profileLogger,
        ILogger<ProfileTypeRepository> profileTypeLogger)
    {
        _context = context;
        _logger = logger;
        _userLogger = userLogger;
        _tokenLogger = tokenLogger;
        _otpLogger = otpLogger;
        _productLogger = productLogger;
        _roleLogger = roleLogger;
        _userRoleLogger = userRoleLogger;
        _refreshTokenLogger = refreshTokenLogger;
        _todoLogger = todoLogger;
        _contentLogger = contentLogger;
        _categoryLogger = categoryLogger;
        _contentTypeLogger = contentTypeLogger;
        _contentCategoryLogger = contentCategoryLogger;
        _contentViewLogger = contentViewLogger;
        _episodeLogger = episodeLogger;
        _emotionLogger = emotionLogger;
        _contentUserReactionLogger = contentUserReactionLogger;
        _userListLogger = userListLogger;
        _userListItemLogger = userListItemLogger;
        _customRefreshTokenLogger = customRefreshTokenLogger;
        _subscriptionPlanLogger = subscriptionPlanLogger;
        _userSubscriptionLogger = userSubscriptionLogger;
        _profileLogger = profileLogger;
        _profileTypeLogger = profileTypeLogger;

        ProductRepository = new Repository<Product>(_context, _productLogger);
        RoleRepository = new Repository<Role>(_context, _roleLogger);
        UserRoleRepository = new Repository<UserRole>(_context, _userRoleLogger);
        TodoRepository = new Repository<Todo>(_context, _todoLogger);
        ContentRepository = new Repository<Content>(_context, _contentLogger);
        CategoryRepository = new Repository<Category>(_context, _categoryLogger);
        ContentTypeRepository = new Repository<ContentType>(_context, _contentTypeLogger);
        ContentCategoryRepository = new Repository<ContentCategory>(_context, _contentCategoryLogger);
        ContentViewRepository = new Repository<ContentView>(_context, _contentViewLogger);
        EpisodeRepository = new Repository<Episode>(_context, _episodeLogger);
        EmotionRepository = new Repository<Emotion>(_context, _emotionLogger);
        ContentUserReactionRepository = new Repository<ContentUserReaction>(_context, _contentUserReactionLogger);
        UserListRepository = new Repository<UserList>(_context, _userListLogger);
        UserListItemRepository = new Repository<UserListItem>(_context, _userListItemLogger);
    }

    public IUserRepository UserRepository
        => _userRepository ??= new UserRepository(_context, _userLogger);


    public IActivationTokenRepository ActivationTokenRepository
        => _activationTokenRepository ??= new ActivationTokenRepository(_context, _tokenLogger);

    public IOtpRepository OtpRepository =>
        _otpRepository ??= new OtpRepository(_context, _otpLogger);

    public IRefreshTokenRepository RefreshTokenRepository =>
        _refreshTokenRepository ??= new RefreshTokenRepository(_context, _customRefreshTokenLogger);

    public ISubscriptionPlanRepository SubscriptionPlanRepository =>
        _subscriptionPlanRepository ??= new SubscriptionPlanRepository(_context, _subscriptionPlanLogger);

    public IUserSubscriptionRepository UserSubscriptionRepository =>
        _userSubscriptionRepository ??= new UserSubscriptionRepository(_context, _userSubscriptionLogger);

    public IProfileRepository ProfileRepository =>
        _profileRepository ??= new ProfileRepository(_context, _profileLogger);

    public IProfileTypeRepository ProfileTypeRepository =>
        _profileTypeRepository ??= new ProfileTypeRepository(_context, _profileTypeLogger);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "Database update error occurred while saving changes");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while saving changes");
            throw;
        }
    }


    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress");
            }

            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _logger.LogInformation("Database transaction started");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error beginning transaction");
            throw;
        }
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No active transaction to commit");
            }

            await _transaction.CommitAsync(cancellationToken);
            _logger.LogInformation("Database transaction committed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error committing transaction");
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction == null)
            {
                _logger.LogWarning("Attempted to rollback transaction, but no transaction is active");
                return;
            }

            await _transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning("Database transaction rolled back");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rolling back transaction");
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context?.Dispose();
    }
}


#region Old UnitOfWork
//using Portal.Domain.Entities;
//using Portal.Domain.Interfaces;
//using Portal.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Portal.Infrastructure.Repositories;

//public class UnitOfWork : IUnitOfWork
//{
//    private readonly AppDbContext _context;

//    public IRepository<Product> ProductRepository { get; }
//    public IRepository<User> UserRepository { get; }
//    public IRepository<Role> RoleRepository { get; }
//    public IRepository<UserRole> UserRoleRepository { get; }
//    public IRepository<OTP> OTPRepository { get; }
//    public IRepository<RefreshToken> RefreshTokenRepository { get; }
//    public IRepository<Todo> TodoRepository { get; }
//    public IRepository<Content> ContentRepository { get; }
//    public IRepository<Category> CategoryRepository { get; }
//    public IRepository<ContentType> ContentTypeRepository { get; }
//    public IRepository<ContentCategory> ContentCategoryRepository { get; }
//    public IRepository<ContentView> ContentViewRepository { get; }
//    public IRepository<Episode> EpisodeRepository { get; }


//    public UnitOfWork(AppDbContext context)
//    {
//        _context = context;
//        ProductRepository = new Repository<Product>(_context);
//        UserRepository = new Repository<User>(_context);
//        RoleRepository = new Repository<Role>(_context);
//        UserRoleRepository = new Repository<UserRole>(_context);
//        OTPRepository = new Repository<OTP>(_context);
//        RefreshTokenRepository = new Repository<RefreshToken>(_context);
//        TodoRepository = new Repository<Todo>(_context);
//        ContentRepository = new Repository<Content>(_context);
//        CategoryRepository = new Repository<Category>(_context);
//        ContentTypeRepository = new Repository<ContentType>(_context);
//        ContentCategoryRepository = new Repository<ContentCategory>(_context);
//        ContentViewRepository = new Repository<ContentView>(_context);
//        EpisodeRepository = new Repository<Episode>(_context);
//    }

//    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
//    {
//        return await _context.SaveChangesAsync(cancellationToken);
//    }

//    public void Dispose()
//    {
//        _context.Dispose();
//    }
//}
#endregion