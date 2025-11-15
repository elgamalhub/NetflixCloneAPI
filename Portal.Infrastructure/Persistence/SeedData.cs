using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public static class SeedData
{
    // Predefined GUIDs for consistency
    public static readonly Guid AdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SubscriberRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static readonly Guid AdminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid SubscriberUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public static readonly Guid AdminOtpId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid SubscriberOtpId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    //public static readonly Guid MovieTypeId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    //public static readonly Guid SeriesTypeId = Guid.Parse("20000000-0000-0000-0000-000000000002");

    public static void ConfigureSeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        var roles = GetRoles();
        modelBuilder.Entity<Role>().HasData(roles);

        // Seed Users
        var users = GetUsers();
        modelBuilder.Entity<User>().HasData(users);

        // Seed UserRoles
        var userRoles = GetUserRoles();
        modelBuilder.Entity<UserRole>().HasData(userRoles);

        // Seed OTPs
        var otps = GetOTPs();
        modelBuilder.Entity<OTP>().HasData(otps);
        // Seed ContentTypes
        modelBuilder.Entity<ContentType>().HasData(GetContentTypes());
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(GetCategories());
    }

    private static List<Role> GetRoles()
    {
        return new List<Role>
        {
            new Role(AdminRoleId, "Admin", "Administrator with full system access"),
            new Role(SubscriberRoleId, "Subscriber", "Subscriber who can manage products and orders")
          
        };
    }

    private static List<User> GetUsers()
    {
        var passwordHasher = new PasswordHasher<User>();
        
        // Create temporary user objects for hashing
        var adminUser = new User(
            AdminUserId,
            "admin@mail.com",
            string.Empty,
            "Admin User",
            "+1234567890",
            "123 Admin Street, Admin City",
            true
        );

        var subscriberUser = new User(
            SubscriberUserId,
            "subscriber@mail.com",
            string.Empty,
            "Subscriber User",
            "+1234567891",
            "456 Subscriber Avenue, Subscriber City",
            true
        );

   

        // Hash passwords
        var adminPasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");
        var subscriberPasswordHash = passwordHasher.HashPassword(subscriberUser, "Subscriber@123");
        return new List<User>
        {
            new User(AdminUserId, "admin@mail.com", adminPasswordHash, "Admin User", "+1234567890", "123 Admin Street, Admin City", true),
            new User(SubscriberUserId, "subscriber@mail.com", subscriberPasswordHash, "Subscriber User", "+1234567891", "456 Subscriber Avenue, Subscriber City", true),
        };
    }

    private static List<UserRole> GetUserRoles()
    {
        return new List<UserRole>
        {
            new UserRole(AdminUserId, AdminRoleId),
            new UserRole(SubscriberUserId, SubscriberRoleId),
        };
    }

    private static List<OTP> GetOTPs()
    {
        // Use fixed dates for seed data consistency
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var expiryDate = new DateTime(2034, 1, 1, 0, 0, 0, DateTimeKind.Utc); // 10 years validity for testing

        return new List<OTP>
        {
            new OTP(AdminOtpId, AdminUserId, "123456", createdAt, expiryDate, false),
            new OTP(SubscriberOtpId, SubscriberUserId, "123456", createdAt, expiryDate, false),
        };
    }
    // ----------------------------
    // Seed Content Types
    // ----------------------------
    private static List<ContentType> GetContentTypes()
    {
        return new List<ContentType>
        {
            new ContentType("Movie",  "فيلم"),
            new ContentType("Show", "مسلسل"),
            new ContentType("Anime", "انمى"),
            new ContentType("Games", "ألعاب"),
        };
    }

    // ----------------------------
    // Seed Categories
    // ----------------------------
    private static List<Category> GetCategories()
    {
        var createdAt = new DateTime(2025, 1, 1);

        return new List<Category>
        {
            new Category(1, "Action",       "حركة",      "Action movies & shows",       "أفلام ومسلسلات حركة"),
            new Category(2, "Drama",        "دراما",      "Drama content",               "أعمال درامية" ),
            new Category(3, "Comedy", "كوميديا", "Comedic movies & shows", "أعمال كوميدية" ),
            new Category(4, "Thriller",     "إثارة",       "Thriller titles",             "أعمال إثارة" ),
            new Category(5, "Romance",      "رومانسي",    "Romantic content",            "أعمال رومانسية" ),
            new Category(6, "Sci-Fi", "خيال علمي", "Science fiction content", "خيال علمي" ),
            new Category(7, "Horror", "رعب", "Horror content", "أعمال رعب" ),
            new Category(8, "Adventure", "مغامرة", "Adventure movies & shows", "مغامرات" ),
        };
    }
}
