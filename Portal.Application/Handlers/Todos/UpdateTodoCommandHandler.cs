using AutoMapper;
using MediatR;
using Portal.Application.Commands.Todos;
using Portal.Application.DTOs;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Todos
{
    public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, TodoDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateTodoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
          _unitOfWork = unitOfWork;
_mapper = mapper;
        }

    public async Task<TodoDto?> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
     {
            var todo = await _unitOfWork.TodoRepository.GetByIdAsync(request.Id, cancellationToken);
        
  if (todo == null)
   return null;

         todo.Update(
       request.NameAr,
   request.NameEn,
     request.DescriptionAr,
   request.DescriptionEn,
     request.IsCompleted
    );

   await _unitOfWork.TodoRepository.UpdateAsync(todo, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

       return _mapper.Map<TodoDto>(todo);
        }
    }
}
