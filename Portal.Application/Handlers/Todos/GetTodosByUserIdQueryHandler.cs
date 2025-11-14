using AutoMapper;
using MediatR;
using Portal.Application.DTOs;
using Portal.Application.Queries.Todos;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Todos
{
    public class GetTodosByUserIdQueryHandler : IRequestHandler<GetTodosByUserIdQuery, IEnumerable<TodoDto>>
    {
    private readonly IUnitOfWork _unitOfWork;
     private readonly IMapper _mapper;

  public GetTodosByUserIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
  {
            _unitOfWork = unitOfWork;
 _mapper = mapper;
   }

   public async Task<IEnumerable<TodoDto>> Handle(GetTodosByUserIdQuery request, CancellationToken cancellationToken)
      {
       var todos = await _unitOfWork.TodoRepository.FindAsync(
         t => t.UserId == request.UserId,
        cancellationToken);

     return todos.Select(t => _mapper.Map<TodoDto>(t));
   }
    }
}
