using MediatR;
using Portal.Application.DTOs;

namespace Portal.Application.Queries.Todos
{
    public class GetTodosByUserIdQuery : IRequest<IEnumerable<TodoDto>>
  {
      public Guid UserId { get; set; }
    }
}
