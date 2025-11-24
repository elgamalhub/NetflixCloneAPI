using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    
    // Subscription & Plans
    public DbSet<PlanType> PlanTypes { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
    
    // Payment
    public DbSet<PaymentType> PaymentTypes { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<PaymentLog> PaymentLogs { get; set; }
    public DbSet<UserCard> UserCards { get; set; }
    public DbSet<Offer> Offers { get; set; }
    public DbSet<WalletPayment> WalletPayments { get; set; }
    
    public DbSet<OTP> OTPs => Set<OTP>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>() ;
    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<Content> Contents => Set<Content>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ContentType> ContentTypes => Set<ContentType>();
    public DbSet<ContentCategory> ContentCategories => Set<ContentCategory>();
    public DbSet<ContentView> ContentViews => Set<ContentView>();
    public DbSet<Emotion> Emotions { get; set; }
    public DbSet<ContentUserReaction> ContentUserReactions { get; set; }
    public DbSet<ProfileSavedContent> ProfileSavedContents { get; set; }
    public DbSet<UserToken> UserActivationTokens { get; set; }
    
    // Registration progress tracking
    public DbSet<UserRegistrationProgress> UserRegistrationProgress { get; set; }
    
    // Profile system
    public DbSet<ProfileType> ProfileTypes { get; set; }
    public DbSet<Profile> Profiles { get; set; }
    //Language & Currncy

 
  
    public DbSet<Curruncy> Curruncies { get; set; }
    public DbSet<Language> Languages { get; set; }


    //Payment Way
   public DbSet<PaymentWay> paymentWays { get; set; }

    //AdminSettings
     public DbSet<AdminSettings>  AdminSettings { get; set; }   
    public DbSet<ProfileActivity> ProfileActivities { get; set; }
    public DbSet<SubtitleAppearance> SubtitleAppearances { get; set; }
    public DbSet<PlaybackSetting> PlaybackSettings { get; set; }
    public DbSet<DataUsageLookup> DataUsageLookups { get; set; }
    public DbSet<ProfileParentControl> ProfileParentControls { get; set; }
    public DbSet<PromoCode> PromoCodes { get; set; }
    public DbSet<UserPromoCode> UserPromoCodes { get; set; }
}
