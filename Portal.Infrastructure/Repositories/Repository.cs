using Microsoft.EntityFrameworkCore;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
 protected readonly DbContext _context;
 protected readonly DbSet<T> _dbSet;

 public Repository(DbContext context)
 {
 _context = context;
 _dbSet = _context.Set<T>();
 }

 public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
 {
 return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
 }

 public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
 {
 return await _dbSet.ToListAsync(cancellationToken);
 }

 public async Task<IEnumerable<T>> FindAsync(
 Expression<Func<T, bool>> predicate,
 CancellationToken cancellationToken = default,
 params Expression<Func<T, object>>[] includes)
 {
 IQueryable<T> query = _dbSet;

 // Apply includes
 foreach (var include in includes)
 {
 query = query.Include(include);
 }

 return await query.Where(predicate).ToListAsync(cancellationToken);
 }

 public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
 {
 await _dbSet.AddAsync(entity, cancellationToken);
 // Note: SaveChanges should be called via UnitOfWork, not here
 return entity;
 }

 public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
 {
 _dbSet.Update(entity);
 // Note: SaveChanges should be called via UnitOfWork, not here
 await Task.CompletedTask;
 }

 public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
 {
 var entity = await GetByIdAsync(id, cancellationToken);
 if (entity != null)
 {
 _dbSet.Remove(entity);
 // Note: SaveChanges should be called via UnitOfWork, not here
 }
 }
}
