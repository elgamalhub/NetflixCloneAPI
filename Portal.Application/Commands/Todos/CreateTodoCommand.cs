using MediatR;
using Portal.Application.DTOs;

namespace Portal.Application.Commands.Todos
{
    public class CreateTodoCommand : IRequest<TodoDto>
    {
    public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string DescriptionAr { get; set; } = null!;
    public string DescriptionEn { get; set; } = null!;
        public Guid UserId { get; set; }
    }
}
