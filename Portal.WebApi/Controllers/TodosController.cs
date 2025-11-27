using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Portal.Application.Commands.Todos;
using Portal.Application.DTOs;
using Portal.Application.Interfaces;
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
        private readonly INotificationService _notificationService;
        
        public TodosController(IMediator mediator, INotificationService notificationService)
        {
       _mediator = mediator;
     _notificationService = notificationService;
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
          
            // Send notification to all subscribers (Adult + Kids profiles)
     var message = $"A new Todo item '{dto.NameEn}' has been added.";
            await _notificationService.SendToAllSubscribersAsync(message, cancellationToken);
      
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
            
            // Send notification to admins about the update
        var message = $"Todo item '{dto.NameEn}' has been updated.";
     await _notificationService.SendToAdminsAsync(message, cancellationToken);
            
            return Ok(result);
     }

        [HttpDelete("{id}")]
        [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteTodoCommand { Id = id };
 await _mediator.Send(command, cancellationToken);
            
            // Send notification to all users
       var message = $"A Todo item has been deleted.";
         await _notificationService.SendToAllAsync(message, cancellationToken);
            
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
