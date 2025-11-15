using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Portal.Application.Commands.Todos;
using Portal.Application.DTOs;
using Portal.Application.Queries.Todos;
using Portal.Domain.Entities;
using Portal.Shared.Dtos;

namespace Portal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IHubContext<NotificationHub> _hubContext;
        public TodosController(IMediator mediator, IHubContext<NotificationHub> hubContext)
        {
            _mediator = mediator;
            _hubContext = hubContext;
        }

        [HttpPost]
  
        public async Task<IActionResult> Create([FromBody] CreateTodoDto dto, CancellationToken cancellationToken)
        {
            var command = new CreateTodoCommand
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                DescriptionAr = dto.DescriptionAr,
                DescriptionEn = dto.DescriptionEn,
                UserId = dto.UserId
            };

            var result = await _mediator.Send(command, cancellationToken);
            var message = $"A new Todo item '{dto.NameAr}' has been added by User X.";
            await _hubContext.Clients.Group("UserGroup").SendAsync("ReceiveNotification", message);
            return Ok(result);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Edit([FromBody] UpdateTodoDto dto, CancellationToken cancellationToken)
        {
            var command = new UpdateTodoCommand
            {
                Id = dto.Id,
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                DescriptionAr = dto.DescriptionAr,
                DescriptionEn = dto.DescriptionEn,
                IsCompleted = dto.IsCompleted
            };

            var result = await _mediator.Send(command, cancellationToken);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteTodoCommand { Id = id };
            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetTodoByIdQuery { Id = id };
            var result = await _mediator.Send(query, cancellationToken);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken cancellationToken)
        {
            var query = new GetTodosByUserIdQuery { UserId = userId };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpPost("filter")]
        [Authorize]
        public async Task<IActionResult> GetAllTodos([FromBody] FilterDto filter, CancellationToken cancellationToken)
        {
            var query = new GetAllTodosQuery { Filter = filter };
            var (todos, totalCount) = await _mediator.Send(query, cancellationToken);
            return Ok(new { todos, totalCount });
        }
    }
}
