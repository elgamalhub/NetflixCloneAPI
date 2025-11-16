using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.ContentViewCommands;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentViewController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ContentViewController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("ViewContent")]
        public async Task<IActionResult> ViewContent([FromBody] AddContentViewCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { Message = "View recorded successfully" });
        }
    }
}
