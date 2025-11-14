using AutoMapper;
using MediatR;
using Portal.Application.Commands.Todos;
using Portal.Application.DTOs;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Todos
{
    public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateTodoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new Todo(
                request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.UserId
            );

            await _unitOfWork.TodoRepository.AddAsync(todo, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<TodoDto>(todo);
        }
    }
}
