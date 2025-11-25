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
    private IAccountRepository? _accountRepository;
    private IActivationTokenRepository? _activationTokenRepository;
    private IOtpRepository? _otpRepository;
    private IRefreshTokenRepository? _refreshTokenRepository;
    private ISubscriptionPlanRepository? _subscriptionPlanRepository;
    private IUserSubscriptionRepository? _userSubscriptionRepository;
    private IProfileRepository? _profileRepository;
    private IProfileTypeRepository? _profileTypeRepository;
    private IRoleRepository? _roleRepository;

    // NEW: Payment-related repositories
    private IPaymentRepository? _paymentRepository;
    private IPaymentLogRepository? _paymentLogRepository;
    private IPaymentTypeRepository? _paymentTypeRepository;
    private IPlanTypeRepository? _planTypeRepository;
    private IUserCardRepository? _userCardRepository;
    private IOfferRepository? _offerRepository;
    private IWalletPaymentRepository? _walletPaymentRepository;
    private IUserRegistrationProgressRepository? _userRegistrationProgressRepository;
    private IPromoCodeRepository? _promoCodeRepository;
    private IUserPromoCodeRepository? _userPromoCodeRepository;
    private IAccessDeviceRepository? _accessDeviceRepository;
    private IMobileDownloadDeviceRepository? _mobileDownloadDeviceRepository;
    private IMobileDownloadRepository? _mobileDownloadRepository;
    private ILookupRepository? _lookupRepository;

  // Generic repositories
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
    public IRepository<ProfileSavedContent> ProfileSavedContentRepository { get; }
    public IRepository<ProfileActivity> ProfileActivityRepository { get; }
    public IRepository<SubtitleAppearance> SubtitleAppearanceRepository { get; }
    public IRepository<PlaybackSetting> PlaybackSettingRepository { get; }
    public IRepository<DataUsageLookup> DataUsageLookupRepository { get; }

    public IRepository<Curruncy> CurruncyRepository { get; }
    public IRepository<Language> LanguageRepository { get; }
    public IRepository<PaymentWay> PaymentWayRepository { get; }

    public IRepository<AdminSettings> AdminSettingsRepository { get; }
    public IRepository<ProfileParentControl> ProfileParentControlRepository { get; }

    public IRepository<ContentLanguage> ContentLanguageRepository { get; }




    // Logger fields for generic repositories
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
    private readonly ILogger<Repository<ProfileSavedContent>> _profileSavedContentLogger;
    private readonly ILogger<Repository<ProfileActivity>> _profileActivityLogger;
    private readonly ILogger<Repository<SubtitleAppearance>> _subtitleAppearanceLogger;
    private readonly ILogger<Repository<PlaybackSetting>> _playbackSettingLogger;

    // Logger fields for custom repositories
    private readonly ILogger<UserRepository> _userLogger;
    private readonly ILogger<ActivationTokenRepository> _tokenLogger;
    private readonly ILogger<AccountRepository> _accountLogger;
    private readonly ILogger<OtpRepository> _otpLogger;
    private readonly ILogger<RefreshTokenRepository> _customRefreshTokenLogger;
    private readonly ILogger<SubscriptionPlanRepository> _subscriptionPlanLogger;
    private readonly ILogger<UserSubscriptionRepository> _userSubscriptionLogger;
    private readonly ILogger<ProfileRepository> _profileLogger;
    private readonly ILogger<ProfileTypeRepository> _profileTypeLogger;
    private readonly ILogger<RoleRepository> _roleLogger; 
    
    // NEW: Logger fields for payment repositories
    private readonly ILogger<PaymentRepository> _paymentLogger;
    private readonly ILogger<PaymentLogRepository> _paymentLogLogger;
    private readonly ILogger<PaymentTypeRepository> _paymentTypeLogger;
    private readonly ILogger<PlanTypeRepository> _planTypeLogger;
    private readonly ILogger<UserCardRepository> _userCardLogger;
    private readonly ILogger<OfferRepository> _offerLogger;
    private readonly ILogger<WalletPaymentRepository> _walletPaymentLogger;
    private readonly ILogger<UserRegistrationProgressRepository> _userRegistrationProgressLogger;
    private readonly ILogger<Repository<Curruncy>> _currncyLogger;
    private readonly ILogger<Repository<Language>> _languagLogger;
    private readonly ILogger<Repository<PaymentWay>> _PaymentWayLogger;
    private readonly ILogger<Repository<AdminSettings>> _adminSettingsLogger;
    private readonly ILogger<Repository<ProfileParentControl>> _profileParentControlLogger;
    private readonly ILogger<PromoCodeRepository> _promoCodeLogger;
    private readonly ILogger<UserPromoCodeRepository> _userPromoCodeLogger;
    private readonly ILogger<Repository<ContentLanguage>> _contentLanguageLogger;




    public UnitOfWork(
        AppDbContext context,
        ILogger<UnitOfWork> logger,
        ILogger<UserRepository> userLogger,
        ILogger<ActivationTokenRepository> tokenLogger,
        ILogger<AccountRepository> accountLogger,
        ILogger<OtpRepository> otpLogger,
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
        ILogger<Repository<ProfileSavedContent>> profileSavedContentLogger,
        ILogger<Repository<ProfileActivity>> profileActivityLogger,
        ILogger<Repository<SubtitleAppearance>> subtitleAppearanceLogger,
        ILogger<Repository<PlaybackSetting>> playbackSettingLogger,
        ILogger<Repository<DataUsageLookup>> dataUsageLookupLogger,
        ILogger<RefreshTokenRepository> customRefreshTokenLogger,
        ILogger<SubscriptionPlanRepository> subscriptionPlanLogger,
        ILogger<UserSubscriptionRepository> userSubscriptionLogger,
        ILogger<ProfileRepository> profileLogger,
        ILogger<ProfileTypeRepository> profileTypeLogger,
        ILogger<Repository<ContentLanguage>> contentLanguageLogger,

        // NEW: Payment repository loggers
        ILogger<PaymentRepository> paymentLogger,
        ILogger<PaymentLogRepository> paymentLogLogger,
        ILogger<PaymentTypeRepository> paymentTypeLogger,
        ILogger<PlanTypeRepository> planTypeLogger,
        ILogger<UserCardRepository> userCardLogger,
        ILogger<OfferRepository> offerLogger,
        ILogger<WalletPaymentRepository> walletPaymentLogger,
        ILogger<UserRegistrationProgressRepository> userRegistrationProgressLogger,
        ILogger<RoleRepository> roleLogger,
          ILogger<Repository<Curruncy>> currncyLogger,
         ILogger<Repository<Language>> languagLogger,
        
         ILogger<Repository<PaymentWay>> PaymentWayLogger,
         
          ILogger<Repository<AdminSettings>> adminSettingsLogger,
          ILogger<Repository<ProfileParentControl>> profileParentControlLogger,
          ILogger<PromoCodeRepository> promoCodeLogger,
ILogger<UserPromoCodeRepository> userPromoCodeLogger
        )
    {
        _context = context;
        _logger = logger;
        _userLogger = userLogger;
        _tokenLogger = tokenLogger;
        _accountLogger = accountLogger;
        _otpLogger = otpLogger;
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
        _profileSavedContentLogger = profileSavedContentLogger;
        _profileActivityLogger = profileActivityLogger;
        _subtitleAppearanceLogger = subtitleAppearanceLogger;
        _playbackSettingLogger = playbackSettingLogger;
        _customRefreshTokenLogger = customRefreshTokenLogger;
        _subscriptionPlanLogger = subscriptionPlanLogger;
        _userSubscriptionLogger = userSubscriptionLogger;
        _profileLogger = profileLogger;
        _profileTypeLogger = profileTypeLogger;
        _roleLogger = roleLogger;
        _currncyLogger = currncyLogger;
        _languagLogger = languagLogger;
        _contentLanguageLogger = contentLanguageLogger;
        ContentLanguageRepository = new Repository<ContentLanguage>(_context, _contentLanguageLogger);



        // NEW: Initialize payment loggers
        _paymentLogger = paymentLogger;
        _paymentLogLogger = paymentLogLogger;
        _paymentTypeLogger = paymentTypeLogger;
        _planTypeLogger = planTypeLogger;
        _userCardLogger = userCardLogger;
        _offerLogger = offerLogger;
        _walletPaymentLogger = walletPaymentLogger;
        _userRegistrationProgressLogger = userRegistrationProgressLogger;
        _PaymentWayLogger=PaymentWayLogger;
        _adminSettingsLogger= adminSettingsLogger;
        _profileParentControlLogger = profileParentControlLogger;
        _promoCodeLogger = promoCodeLogger;
        _userPromoCodeLogger = userPromoCodeLogger;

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
        ProfileSavedContentRepository = new Repository<ProfileSavedContent>(_context, _profileSavedContentLogger);
        


        ///////////
        CurruncyRepository = new Repository<Curruncy>(_context, _currncyLogger);
        LanguageRepository = new Repository<Language>(_context, _languagLogger);
        PaymentWayRepository = new Repository<PaymentWay>(_context, _PaymentWayLogger);
        ///
        AdminSettingsRepository = new Repository<AdminSettings>(_context,_adminSettingsLogger);
        ProfileParentControlRepository = new Repository<ProfileParentControl>(_context, _profileParentControlLogger);


        ProfileActivityRepository = new Repository<ProfileActivity>(_context, _profileActivityLogger);
        SubtitleAppearanceRepository = new Repository<SubtitleAppearance>(_context, _subtitleAppearanceLogger);
        PlaybackSettingRepository = new Repository<PlaybackSetting>(_context, _playbackSettingLogger);
        DataUsageLookupRepository = new Repository<DataUsageLookup>(_context, dataUsageLookupLogger);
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

    public IRoleRepository RoleRepository =>
        _roleRepository ??= new RoleRepository(_context, _roleLogger);

    // NEW: Payment repository properties
    public IPaymentRepository PaymentRepository =>
        _paymentRepository ??= new PaymentRepository(_context, _paymentLogger);

    public IPaymentLogRepository PaymentLogRepository =>
        _paymentLogRepository ??= new PaymentLogRepository(_context, _paymentLogLogger);

    public IPaymentTypeRepository PaymentTypeRepository =>
        _paymentTypeRepository ??= new PaymentTypeRepository(_context, _paymentTypeLogger);

    public IPlanTypeRepository PlanTypeRepository =>
        _planTypeRepository ??= new PlanTypeRepository(_context, _planTypeLogger);

    public IUserCardRepository UserCardRepository =>
  _userCardRepository ??= new UserCardRepository(_context, _userCardLogger);

 public IOfferRepository OfferRepository =>
        _offerRepository ??= new OfferRepository(_context, _offerLogger);

    public IWalletPaymentRepository WalletPaymentRepository =>
        _walletPaymentRepository ??= new WalletPaymentRepository(_context, _walletPaymentLogger);

    public IUserRegistrationProgressRepository UserRegistrationProgressRepository =>
        _userRegistrationProgressRepository ??= new UserRegistrationProgressRepository(_context, _userRegistrationProgressLogger);

    public IAccountRepository AccountRepository =>
     _accountRepository ??= new AccountRepository(_context, _accountLogger);

    public IPromoCodeRepository PromoCodeRepository =>
        _promoCodeRepository ??= new PromoCodeRepository(_context, _promoCodeLogger);

    public IUserPromoCodeRepository UserPromoCodeRepository =>
        _userPromoCodeRepository ??= new UserPromoCodeRepository(_context, _userPromoCodeLogger);

    public IAccessDeviceRepository AccessDeviceRepository => _accessDeviceRepository ??= new Portal.Infrastructure.Persistence.Repositories.AccessDeviceRepository(_context);
public IMobileDownloadDeviceRepository MobileDownloadDeviceRepository => _mobileDownloadDeviceRepository ??= new Portal.Infrastructure.Persistence.Repositories.MobileDownloadDeviceRepository(_context);
public IMobileDownloadRepository MobileDownloadRepository => _mobileDownloadRepository ??= new Portal.Infrastructure.Persistence.Repositories.MobileDownloadRepository(_context);
public ILookupRepository LookupRepository => _lookupRepository ??= new Portal.Infrastructure.Persistence.Repositories.LookupRepository(_context);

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