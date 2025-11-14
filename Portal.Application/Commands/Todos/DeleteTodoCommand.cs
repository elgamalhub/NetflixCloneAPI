using MediatR;

namespace Portal.Application.Commands.Todos
{
    public class DeleteTodoCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
    }
}
