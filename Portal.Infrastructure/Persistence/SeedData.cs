using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public static class SeedData
{
    // Predefined GUIDs for consistency
    public static readonly Guid AdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SellerRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid CustomerRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static readonly Guid AdminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid SellerUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid CustomerUserId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    public static readonly Guid AdminOtpId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid SellerOtpId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid CustomerOtpId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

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
    }

    private static List<Role> GetRoles()
    {
        return new List<Role>
        {
            new Role(AdminRoleId, "Admin", "Administrator with full system access"),
            new Role(SellerRoleId, "Seller", "Seller who can manage products and orders"),
            new Role(CustomerRoleId, "Customer", "Customer who can browse and purchase products")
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

        var sellerUser = new User(
            SellerUserId,
            "seller@mail.com",
            string.Empty,
            "Seller User",
            "+1234567891",
            "456 Seller Avenue, Seller City",
            true
        );

        var customerUser = new User(
            CustomerUserId,
            "customer@mail.com",
            string.Empty,
            "Customer User",
            "+1234567892",
            "789 Customer Road, Customer City",
            true
        );

        // Hash passwords
        var adminPasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");
        var sellerPasswordHash = passwordHasher.HashPassword(sellerUser, "Seller@123");
        var customerPasswordHash = passwordHasher.HashPassword(customerUser, "Customer@123");

        return new List<User>
        {
            new User(AdminUserId, "admin@mail.com", adminPasswordHash, "Admin User", "+1234567890", "123 Admin Street, Admin City", true),
            new User(SellerUserId, "seller@mail.com", sellerPasswordHash, "Seller User", "+1234567891", "456 Seller Avenue, Seller City", true),
            new User(CustomerUserId, "customer@mail.com", customerPasswordHash, "Customer User", "+1234567892", "789 Customer Road, Customer City", true)
        };
    }

    private static List<UserRole> GetUserRoles()
    {
        return new List<UserRole>
        {
            new UserRole(AdminUserId, AdminRoleId),
            new UserRole(SellerUserId, SellerRoleId),
            new UserRole(CustomerUserId, CustomerRoleId)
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
            new OTP(SellerOtpId, SellerUserId, "123456", createdAt, expiryDate, false),
            new OTP(CustomerOtpId, CustomerUserId, "123456", createdAt, expiryDate, false)
        };
    }
}
