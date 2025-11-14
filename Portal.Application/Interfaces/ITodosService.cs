using Portal.Shared.Dtos;
using Portal.Domain.Entities;

namespace Portal.Application.Interfaces;

public interface ITodosService
{
    Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken = default);
    Task<Todo?> EditAsync(Todo todo, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Todo>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Todo> Todos, int TotalCount)> GetAllTodosAsync(FilterDto filter, CancellationToken cancellationToken = default);
}
