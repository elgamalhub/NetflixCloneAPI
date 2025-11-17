using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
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
    public DbSet<UserList> UserLists { get; set; }
    public DbSet<UserListItem> UserListItems { get; set; }
    public DbSet<UserActivationToken> UserActivationTokens { get; set; }
    
    // Profile system
    public DbSet<ProfileType> ProfileTypes { get; set; }
    public DbSet<Profile> Profiles { get; set; }
}
