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
    public static readonly Guid AdminUserId1 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid AdminUserId2 = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    public static readonly Guid SubscriberUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid SubscriberUserId1 = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid SubscriberUserId2 = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid SubscriberUserId3 = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

    public static readonly Guid AdminOtpId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid AdminOtpId1 = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid AdminOtpId2 = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    public static readonly Guid SubscriberOtpId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid SubscriberOtpId1 = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid SubscriberOtpId2 = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid SubscriberOtpId3 = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeeb");


    public static readonly Guid LoveEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000001");
    public static readonly Guid LikeEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000002");
    public static readonly Guid HahaEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000003");
    public static readonly Guid WowEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000004");
    public static readonly Guid SadEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000005");
    public static readonly Guid AngryEmotionId = Guid.Parse("E0000000-0000-0000-0000-000000000006");

    // Profile Type GUIDs
    public static readonly Guid AdultProfileTypeId = Guid.Parse("A1111111-1111-1111-1111-111111111111");
    public static readonly Guid KidProfileTypeId = Guid.Parse("A2222222-2222-2222-2222-222222222222");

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
        // Seed Emotions
        modelBuilder.Entity<Emotion>().HasData(GetEmotions());

        // Seed ProfileTypes
        modelBuilder.Entity<ProfileType>().HasData(GetProfileTypes());

        // Seed Profiles
        modelBuilder.Entity<Profile>().HasData(GetProfiles());
        // Seed MobileDownloadDevices
        modelBuilder.Entity<MobileDownloadDevice>().HasData(GetMobileDownloadDevices());
        // Seed Lookups
        modelBuilder.Entity<Lookup>().HasData(GetLookups());
        
        // Seed AdminSettings
        modelBuilder.Entity<AdminSettings>().HasData(GetAdminSettings());
        
        // Seed DataUsageLookup
        modelBuilder.Entity<DataUsageLookup>().HasData(new[] {
            new DataUsageLookup { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "Auto" },
            new DataUsageLookup { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Low" },
            new DataUsageLookup { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Medium" },
            new DataUsageLookup { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "High" }
        });
    }

    private static List<Role> GetRoles()
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return new List<Role>
        {
            new Role(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Admin", "Administrator with full system access") { CreatedAt = createdAt },
            new Role(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Subscriber", "Subscriber who can manage products and orders") { CreatedAt = createdAt }
        };
    }

    private static List<User> GetUsers()
    {
        var passwordHasher = new PasswordHasher<User>();
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        // Create temporary user objects for hashing
        var adminUser = new User(
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            AdminRoleId,
            "admin@mail.com",
            string.Empty,
            "Admin User",
            "+1234567890",
            "123 Admin Street, Admin City",
            true
        );
        var subscriberUser = new User(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            SubscriberRoleId,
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
            new User(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), AdminRoleId, "azmyahmedbasuony@gmail.com", adminPasswordHash, "Admin User", "+1234567890", "123 Admin Street, Admin City", true) { CreatedAt = createdAt },
            new User(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SubscriberRoleId, "ahmedrooshdi@gmail.com", subscriberPasswordHash, "Subscriber User", "+1234567891", "456 Subscriber Avenue, Subscriber City", true) { CreatedAt = createdAt },
            new User(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), AdminRoleId, "khamiesm132@gmail.com", adminPasswordHash, "Admin User", "+1234567890", "123 Admin Street, Admin City", true) { CreatedAt = createdAt },
            new User(Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), SubscriberRoleId, "ahmedtalaat20011@gmail.com", subscriberPasswordHash, "Subscriber User", "+1234567891", "456 Subscriber Avenue, Subscriber City", true) { CreatedAt = createdAt },
            new User(Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccce"), AdminRoleId, "abdoe3303@gmail.com", adminPasswordHash, "Admin User", "+1234567890", "123 Admin Street, Admin City", true) { CreatedAt = createdAt },
            new User(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), SubscriberRoleId, "azmyahmedbasuony@outlook.com", subscriberPasswordHash, "Subscriber User", "+1234567891", "456 Subscriber Avenue, Subscriber City", true) { CreatedAt = createdAt },

            new User(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), SubscriberRoleId, "ahmed.elgamal.dev22@gmail.com", subscriberPasswordHash, "Subscriber User", "+1234567891", "456 Subscriber Avenue, Subscriber City", true) { CreatedAt = createdAt }
        };
    }

    private static List<UserRole> GetUserRoles()
    {
        var assignedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return new List<UserRole>
        {
            new UserRole(AdminUserId, AdminRoleId) { AssignedAt = assignedAt },
            new UserRole(SubscriberUserId, SubscriberRoleId) { AssignedAt = assignedAt },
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
            new ContentType(Guid.Parse("10000000-0000-0000-0000-000000000001"),"Movies", "افلام"),
            new ContentType(Guid.Parse("20000000-0000-0000-0000-000000000002"),"Shows", "مسلسلات"),
            new ContentType(Guid.Parse("30000000-0000-0000-0000-000000000003"),"Games", "ألعاب"),
            new ContentType(Guid.Parse("40000000-0000-0000-0000-000000000004"),"New & Popular", "الجديد والشائع"),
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
            new Category(Guid.Parse("10000000-0000-0000-0000-000000000001"),"Action", "حركة", "Action movies & shows", "أفلام ومسلسلات حركة",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("20000000-0000-0000-0000-000000000002"),"Dramas", "دراما", "Drama content", "أعمال درامية",Guid.Parse("10000000-0000-0000-0000-000000000001") ),
            new Category(Guid.Parse("30000000-0000-0000-0000-000000000003"),"Comedies", "كوميديا", "Comedic movies & shows", "أعمال كوميدية",Guid.Parse("10000000-0000-0000-0000-000000000001") ),
            new Category(Guid.Parse("40000000-0000-0000-0000-000000000004"),"Thriller", "إثارة", "Thriller titles", "أعمال إثارة",Guid.Parse("10000000-0000-0000-0000-000000000001") ),
            new Category(Guid.Parse("50000000-0000-0000-0000-000000000005"),"Romance", "رومانسي", "Romantic content", "أعمال رومانسية" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("60000000-0000-0000-0000-000000000006"),"Sci-Fi", "خيال علمي", "Science fiction content", "خيال علمي" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("70000000-0000-0000-0000-000000000007"),"Horror", "رعب", "Horror content", "أعمال رعب",Guid.Parse("10000000-0000-0000-0000-000000000001") ),
            new Category(Guid.Parse("80000000-0000-0000-0000-000000000008"),"Anime", "أنيمي", "Anime shows and movies", "أنيمي",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("90000000-0000-0000-0000-000000000009"),"Award-Winning", "حائز على جوائز", "Award-winning content", "أعمال حائزة على جوائز",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("A0000000-0000-0000-0000-00000000000A"),"Classics", "كلاسيكيات", "Classic movies and shows", "أعمال كلاسيكية",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("B0000000-0000-0000-0000-00000000000B"),"Crime", "جريمة", "Crime movies and shows", "أعمال جريمة",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("C0000000-0000-0000-0000-00000000000C"),"Documentaries", "وثائقيات", "Documentary films and series", "أفلام ومسلسلات وثائقية",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("D0000000-0000-0000-0000-00000000000D"),"Egyptian Movies", "أفلام مصرية", "Egyptian movies and shows", "أفلام ومسلسلات مصرية",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("E0000000-0000-0000-0000-00000000000E"),"Fantasy", "خيال", "Fantasy movies and shows", "أعمال خيال",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("F0000000-0000-0000-0000-00000000000F"),"Holiday Magic", "سحر العطلات", "Holiday themed content", "أعمال خاصة بالعطلات",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("11000000-0000-0000-0000-000000000011"),"Hollywood", "هوليوود", "Hollywood movies and shows", "أعمال هوليوود",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("12000000-0000-0000-0000-000000000012"),"Independent", "مستقل", "Independent films", "أفلام مستقلة",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("13000000-0000-0000-0000-000000000013"),"Kids & Family", "أطفال وعائلة", "Content for kids and families", "أعمال للأطفال والعائلة",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("14000000-0000-0000-0000-000000000014"),"Music & Musicals", "موسيقى واستعراضات", "Musical movies and shows", "أفلام ومسلسلات موسيقية" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("15000000-0000-0000-0000-000000000015"),"Shorts", "أفلام قصيرة", "Short films and episodes", "أعمال قصيرة" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("16000000-0000-0000-0000-000000000016"),"Sports", "رياضة", "Sports related content", "أعمال رياضية" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("17000000-0000-0000-0000-000000000017"),"Stand-Up Comedy", "كوميديا ارتجالية", "Stand-up comedy specials", "عروض كوميديا ارتجالية" ,Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("18000000-0000-0000-0000-000000000018"),"Who's the Real Monster?", "من هو الوحش الحقيقي؟", "Mystery and suspense content", "أعمال غموض وإثارة",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("19000000-0000-0000-0000-000000000019"),"Your Zodiac Watchlist", "قائمة مراقبتك حسب برجك", "Content curated by zodiac sign", "أعمال مخصصة حسب الأبراج",Guid.Parse("10000000-0000-0000-0000-000000000001")),
            new Category(Guid.Parse("10000000-0000-0000-0000-000000000020"),"Tv Action", "حركة", "Action movies & shows", "أفلام ومسلسلات حركة",Guid.Parse("20000000-0000-0000-0000-000000000002")),
            new Category(Guid.Parse("20000000-0000-0000-0000-000000000021"),"Tv Dramas", "دراما", "Drama content", "أعمال درامية",Guid.Parse("20000000-0000-0000-0000-000000000002") ),
            new Category(Guid.Parse("30000000-0000-0000-0000-000000000022"),"Tv Comedies", "كوميديا", "Comedic movies & shows", "أعمال كوميدية",Guid.Parse("20000000-0000-0000-0000-000000000002") ),
            new Category(Guid.Parse("40000000-0000-0000-0000-000000000023"),"Tv Thriller", "إثارة", "Thriller titles", "أعمال إثارة",Guid.Parse("20000000-0000-0000-0000-000000000002")),
        };
    }

    private static List<Emotion> GetEmotions()
    {
        return new List<Emotion>
        {
            new Emotion(LoveEmotionId, "Love", "حب", "❤️", 1),
            new Emotion(LikeEmotionId, "Like", "إعجاب", "👍", 2),
            new Emotion(HahaEmotionId, "Haha", "ضحك", "😂", 3),
            new Emotion(WowEmotionId, "Wow", "واو", "😮", 4),
            new Emotion(SadEmotionId, "Sad", "حزين", "😢", 5),
            new Emotion(AngryEmotionId, "Angry", "غاضب", "😠", 6)
        };
    }

    // ----------------------------
    // Seed ProfileTypes
    // ----------------------------
    private static List<ProfileType> GetProfileTypes()
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return new List<ProfileType>
        {
            new ProfileType
            {
                Id = AdultProfileTypeId,
                Name = "Adult",
                DisplayName = "Adult",
                Description = "Profile for adult users with access to all content",
                IsActive = true,
                CreatedAt = createdAt
            },
            new ProfileType
            {
                Id = KidProfileTypeId,
                Name = "Kid",
                DisplayName = "Kids",
                Description = "Profile for children with age-appropriate content only",
                IsActive = true,
                CreatedAt = createdAt
            }
        };
    }

    // ----------------------------
    // Seed Profiles
    // ----------------------------
    private static List<Profile> GetProfiles()
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // List of subscriber user IDs and their profile GUIDs
        var subscriberProfiles = new[]
        {
            new {
                UserId = SubscriberUserId,
                AdultLockedId = Guid.Parse("A1111111-1111-1111-1111-111111111111"),
                AdultUnlockedId = Guid.Parse("A1111111-1111-1111-1111-111111111112"),
                KidId = Guid.Parse("A2222222-2222-2222-2222-222222222222")
            },
            new {
                UserId = SubscriberUserId1,
                AdultLockedId = Guid.Parse("A3333333-3333-3333-3333-333333333333"),
                AdultUnlockedId = Guid.Parse("A3333333-3333-3333-3333-333333333334"),
                KidId = Guid.Parse("A4444444-4444-4444-4444-444444444444")
            },
            new {
                UserId = SubscriberUserId3,
                AdultLockedId = Guid.Parse("A5555555-5555-5555-5555-555555555555"),
                AdultUnlockedId = Guid.Parse("A5555555-5555-5555-5555-555555555556"),
                KidId = Guid.Parse("A5555555-5555-5555-5555-555555555557")
            }
        };

        var profiles = new List<Profile>();
        foreach (var sp in subscriberProfiles)
        {
            // 1. Adult profile, locked, with pincode
            profiles.Add(new Profile(
                id: sp.AdultLockedId,
                userId: sp.UserId,
                name: "Adult Profile",
                profileTypeId: AdultProfileTypeId,
                avatarUrl: "/avatars/adult-1.png",
                isLocked: true,
                email: null
            ) { IsPrimary = true, PinCode = "123456" });

            // 2. Adult profile, unlocked
            profiles.Add(new Profile(
                id: sp.AdultUnlockedId,
                userId: sp.UserId,
                name: "Adult Profile 2",
                profileTypeId: AdultProfileTypeId,
                avatarUrl: "/avatars/adult-2.png",
                isLocked: false,
                email: null
            ));

            // 3. Kid profile, unlocked
            profiles.Add(new Profile(
                id: sp.KidId,
                userId: sp.UserId,
                name: "Kid Profile",
                profileTypeId: KidProfileTypeId,
                avatarUrl: "/avatars/kid-1.png",
                isLocked: false,
                email: null
            ));
        }
        return profiles;
    }

    // ----------------------------
    // Seed MobileDownloadDevices (2 devices per user)
    // ----------------------------
    private static List<MobileDownloadDevice> GetMobileDownloadDevices()
    {
      var devices = new List<MobileDownloadDevice>();
    
        // All user IDs from seed data with device assignments
  var userDevices = new[]
 {
   new { UserId = AdminUserId, Device1 = "iPhone 14 Pro", Device2 = "iPad Pro" },
            new { UserId = AdminUserId2, Device1 = "Samsung Galaxy S23", Device2 = "Xiaomi 13" },
        new { UserId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccce"), Device1 = "Google Pixel 8", Device2 = "OnePlus 11" },
            new { UserId = SubscriberUserId, Device1 = "iPhone 14 Pro", Device2 = "Samsung Galaxy S23" },
       new { UserId = SubscriberUserId1, Device1 = "iPad Pro", Device2 = "Google Pixel 8" },
   new { UserId = SubscriberUserId2, Device1 = "OnePlus 11", Device2 = "Xiaomi 13" },
   new { UserId = SubscriberUserId3, Device1 = "iPhone 14 Pro", Device2 = "iPad Pro" }
        };

        foreach (var user in userDevices)
        {
            // Device 1 for this user
        devices.Add(new MobileDownloadDevice
       {
                Id = Guid.NewGuid(),
      UserId = user.UserId,
  Name = user.Device1
  });

   // Device 2 for this user
 devices.Add(new MobileDownloadDevice
   {
            Id = Guid.NewGuid(),
     UserId = user.UserId,
  Name = user.Device2
            });
  }

    return devices;
    }

    // ----------------------------
    // Seed Lookups (languages, currencies, payment ways, etc.)
    // ----------------------------
    private static List<Lookup> GetLookups()
    {
        return new List<Lookup>
     {
            // Languages
new Lookup { Id = Guid.Parse("A0000000-1111-0000-0000-000000000001"), NameAr = "العربية", NameEn = "Arabic", Type = "Lang" },
            new Lookup { Id = Guid.Parse("A0000000-1111-0000-0000-000000000002"), NameAr = "الإنجليزية", NameEn = "English", Type = "Lang" },
 // Currencies
            new Lookup { Id = Guid.Parse("C0000000-0000-0000-0000-000000000001"), NameAr = "دولار", NameEn = "US Dollar", Type = "Currency" },
            new Lookup { Id = Guid.Parse("C0000000-0000-0000-0000-000000000002"), NameAr = "جنيه", NameEn = "Egyptian Pound", Type = "Currency" },
      // Payment Ways
            new Lookup { Id = Guid.Parse("B0000000-2222-0000-0000-000000000001"), NameAr = "Paybal", NameEn = "Paybal", Type = "PaymentWay" },
            new Lookup { Id = Guid.Parse("B0000000-2222-0000-0000-000000000002"), NameAr = "Paymob", NameEn = "Paymob", Type = "PaymentWay" }
        };
    }

    // ----------------------------
    // Seed AdminSettings
    // ----------------------------
    private static List<AdminSettings> GetAdminSettings()
    {
        return new List<AdminSettings>
        {
            new AdminSettings
{
            LangId = Guid.Parse("A0000000-1111-0000-0000-000000000002"), // English
    CurrId = Guid.Parse("C0000000-0000-0000-0000-000000000002"), // Egyptian Pound
              PaymentwayId = Guid.Parse("B0000000-2222-0000-0000-000000000002"), // Paymob
         PlatFormNAme = "Netflix Clone",
          SupporEmail = "support@netflixclone.com",
         HomePageVedioUrl = "https://example.com/videos/home.mp4",
       TVShowUrl = "https://example.com/videos/tvshows.mp4",
     MoviesDefualtPreviewUrl = "https://example.com/videos/movies.mp4",
  GamsDefualtPreviewUrl = "https://example.com/videos/games.mp4",
    EmailNotifications = true,
   PushNotifications = true,
       SmsNotifications = false
      }
        };
    }
}
