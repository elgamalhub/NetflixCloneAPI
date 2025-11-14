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
