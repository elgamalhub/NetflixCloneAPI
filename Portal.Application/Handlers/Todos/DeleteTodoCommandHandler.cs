using MediatR;
using Portal.Application.Commands.Todos;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Todos
{
    public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;

  public DeleteTodoCommandHandler(IUnitOfWork unitOfWork)
        {
 _unitOfWork = unitOfWork;
     }

   public async Task<Unit> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
     {
     await _unitOfWork.TodoRepository.DeleteAsync(request.Id, cancellationToken);
       await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Unit.Value;
  }
    }
}
