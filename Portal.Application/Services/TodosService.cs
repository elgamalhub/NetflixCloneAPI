using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.Dtos;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;

namespace Portal.Application.Services
{
 public class TodosService : ITodosService
 {
 private readonly IUnitOfWork _unitOfWork;
 public TodosService(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }

 public async Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken = default)
 {
 var created = await _unitOfWork.TodoRepository.AddAsync(todo, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return created;
 }

 public async Task<Todo?> EditAsync(Todo todo, CancellationToken cancellationToken = default)
 {
 var existing = await _unitOfWork.TodoRepository.GetByIdAsync(todo.Id, cancellationToken);
 if (existing == null) return null;
 // Update properties
 existing = UpdateTodo(existing, todo);
 await _unitOfWork.TodoRepository.UpdateAsync(existing, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return existing;
 }

 public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
 {
 await _unitOfWork.TodoRepository.DeleteAsync(id, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }

 public async Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
 {
 return await _unitOfWork.TodoRepository.GetByIdAsync(id, cancellationToken);
 }

 public async Task<IEnumerable<Todo>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
 {
 return await _unitOfWork.TodoRepository.FindAsync(x => x.UserId == userId, cancellationToken);
 }

 public async Task<(IEnumerable<Todo> Todos, int TotalCount)> GetAllTodosAsync(FilterDto filter, CancellationToken cancellationToken = default)
 {
 var query = (await _unitOfWork.TodoRepository.GetAllAsync(cancellationToken)).AsQueryable();
 if (!string.IsNullOrEmpty(filter.SearchText))
 {
 query = query.Where(x => x.NameAr.Contains(filter.SearchText) || x.NameEn.Contains(filter.SearchText) || x.DescriptionAr.Contains(filter.SearchText) || x.DescriptionEn.Contains(filter.SearchText));
 }
 if (!string.IsNullOrEmpty(filter.SortBy))
 {
 var prop = typeof(Todo).GetProperty(filter.SortBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
 if (prop != null)
 {
 query = filter.IsDescending
 ? query.OrderByDescending(x => prop.GetValue(x, null))
 : query.OrderBy(x => prop.GetValue(x, null));
 }
 }
 int totalCount = query.Count();
 query = query.Skip((filter.PageNumber -1) * filter.PageSize).Take(filter.PageSize);
 return (query.ToList(), totalCount);
 }

 private Todo UpdateTodo(Todo existing, Todo updated)
 {
 // Update only allowed properties
 // You may want to add more logic here
 existing.GetType().GetProperty("NameAr")?.SetValue(existing, updated.NameAr);
 existing.GetType().GetProperty("NameEn")?.SetValue(existing, updated.NameEn);
 existing.GetType().GetProperty("DescriptionAr")?.SetValue(existing, updated.DescriptionAr);
 existing.GetType().GetProperty("DescriptionEn")?.SetValue(existing, updated.DescriptionEn);
 existing.GetType().GetProperty("IsCompleted")?.SetValue(existing, updated.IsCompleted);
 existing.GetType().GetProperty("UpdatedAt")?.SetValue(existing, DateTime.UtcNow);
 return existing;
 }
 }
}
