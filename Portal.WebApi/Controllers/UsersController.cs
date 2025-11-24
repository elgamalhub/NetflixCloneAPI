using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.Admin;
using Portal.Application.Queries.Admin;
using Portal.Shared.DTOs;


[ApiController]
[Route("api/admin/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create-admin")]
    public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminUserCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("delete/{id:guid}")]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id));
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("deactivate/{id:guid}")]
    public async Task<IActionResult> DeactivateUser([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new DeactivateUserCommand(id));
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("activate/{id:guid}")]
    public async Task<IActionResult> ActivateUser([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new ActivateUserCommand(id));
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var query = new GetAllUsersQuery
        {
            Search = search,
            Status = status,
            Page = page,
            Size = size
        };

        var result = await _mediator.Send(query);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}