using MediatR;
using Portal.Application.DTOs;

namespace Portal.Application.Queries.Todos
{
  public class GetTodoByIdQuery : IRequest<TodoDto?>
    {
      public Guid Id { get; set; }
  }
}
