using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
 public DbSet<Product> Products => Set<Product>();
 public DbSet<User> Users => Set<User>();
 public DbSet<Role> Roles => Set<Role>();
 public DbSet<UserRole> UserRoles => Set<UserRole>();
 public DbSet<OTP> OTPs => Set<OTP>();
 public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
 public DbSet<Todo> Todos => Set<Todo>();
}
