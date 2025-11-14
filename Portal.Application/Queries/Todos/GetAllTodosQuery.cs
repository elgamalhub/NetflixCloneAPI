using MediatR;
using Portal.Application.DTOs;
using Portal.Shared.Dtos;

namespace Portal.Application.Queries.Todos
{
    public class GetAllTodosQuery : IRequest<(IEnumerable<TodoDto> Todos, int TotalCount)>
    {
        public FilterDto Filter { get; set; } = null!;
    }
}
