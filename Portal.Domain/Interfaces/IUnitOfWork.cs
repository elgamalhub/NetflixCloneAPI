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
    IAccountRepository AccountRepository { get; }
    IProfileRepository ProfileRepository { get; }
    IProfileTypeRepository ProfileTypeRepository { get; }

    IRepository<Content> ContentRepository { get; }
    IRepository<Language> LanguageRepository { get; }
    IRepository<ContentLanguage> ContentLanguageRepository { get; }

    // NEW: Payment and Plan repositories
    IPaymentRepository PaymentRepository { get; }
    IPaymentLogRepository PaymentLogRepository { get; }
    IPaymentTypeRepository PaymentTypeRepository { get; }
    IPlanTypeRepository PlanTypeRepository { get; }
    IUserCardRepository UserCardRepository { get; }
    IOfferRepository OfferRepository { get; }
    IRoleRepository RoleRepository { get; }
    IWalletPaymentRepository WalletPaymentRepository { get; }
    IUserRegistrationProgressRepository UserRegistrationProgressRepository { get; }
    IPromoCodeRepository PromoCodeRepository { get; }
    IUserPromoCodeRepository UserPromoCodeRepository { get; }
    IAccessDeviceRepository AccessDeviceRepository { get; }
    IMobileDownloadDeviceRepository MobileDownloadDeviceRepository { get; }
    IMobileDownloadRepository MobileDownloadRepository { get; }
    ILookupRepository LookupRepository { get; }

    // Generic repositories (for entities without custom repos)
    IRepository<Todo> TodoRepository { get; }
    IRepository<Episode> EpisodeRepository { get; }
    IRepository<UserRole> UserRoleRepository { get; }
    IRepository<Category> CategoryRepository { get; }
    IRepository<ContentType> ContentTypeRepository { get; }
    IRepository<ContentView> ContentViewRepository { get; }
    IRepository<ContentCategory> ContentCategoryRepository { get; }
    IRepository<Emotion> EmotionRepository { get; }
    IRepository<ContentUserReaction> ContentUserReactionRepository { get; }
    IRepository<ProfileSavedContent> ProfileSavedContentRepository { get; }
    IRepository<ProfileActivity> ProfileActivityRepository { get; }
    IRepository<SubtitleAppearance> SubtitleAppearanceRepository { get; }
    IRepository<PlaybackSetting> PlaybackSettingRepository { get; }
    IRepository<DataUsageLookup> DataUsageLookupRepository { get; }
    IRepository<Curruncy> CurruncyRepository { get; }
    IRepository<PaymentWay> PaymentWayRepository { get; }
    IRepository<AdminSettings> AdminSettingsRepository { get; }   
    IRepository<ProfileParentControl> ProfileParentControlRepository { get; }

    // Transaction and save methods
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);


}
