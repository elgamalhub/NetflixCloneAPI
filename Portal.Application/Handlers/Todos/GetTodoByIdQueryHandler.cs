using AutoMapper;
using MediatR;
using Portal.Application.DTOs;
using Portal.Application.Queries.Todos;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Todos
{
    public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
  {
 private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTodoByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
   {
      _unitOfWork = unitOfWork;
     _mapper = mapper;
        }

    public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
        {
        var todo = await _unitOfWork.TodoRepository.GetByIdAsync(request.Id, cancellationToken);
      return todo == null ? null : _mapper.Map<TodoDto>(todo);
      }
    }
}
