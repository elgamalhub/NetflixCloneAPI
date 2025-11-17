using System.Linq.Expressions;

namespace Portal.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    // Get by ID
    Task<T?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<T?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // Get all
    Task<IEnumerable<T>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IEnumerable<T>> GetAllAsync(
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // Find with predicate
    Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // First or default
    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // Single or default
    Task<T?> SingleOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // Check existence
    Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    // Count
    Task<int> CountAsync(
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    // ============= WRITE OPERATIONS =============

    // Add
    Task<T> AddAsync(
        T entity,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default);

    // Update
    Task UpdateAsync(
        T entity,
        CancellationToken cancellationToken = default);

    Task UpdateRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default);

    // Delete
    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        T entity,
        CancellationToken cancellationToken = default);

    Task DeleteRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default);

    // ============= PAGINATION =============

    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        Expression<Func<T, bool>>? predicate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

    // ============= ORDERING =============

    Task<IEnumerable<T>> GetOrderedAsync<TKey>(
        Expression<Func<T, TKey>> orderBy,
        bool ascending = true,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<T>> GetOrderedAsync<TKey>(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, TKey>> orderBy,
        bool ascending = true,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object>>[] includes);

}


#region Old IRepository
//using System.Linq.Expressions;

//namespace Portal.Domain.Interfaces;

//public interface IRepository<T> where T : class
//{
//    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
//    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
//    Task<IEnumerable<T>> FindAsync(
//        Expression<Func<T, bool>> predicate, 
//   CancellationToken cancellationToken = default,
//        params Expression<Func<T, object>>[] includes);
//    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
//    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
//    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
//}
#endregion