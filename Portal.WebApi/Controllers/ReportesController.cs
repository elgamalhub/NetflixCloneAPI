using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.AdminQuries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly IMediator mediator;
        public ReportesController(IMediator _mediator)
        {
            mediator = _mediator;
            
        }




        /// <summary>
        /// Get users with pagination
        /// </summary>
        [HttpGet("getfilterdusers")]
     
        public async Task<IActionResult> GetAllUsers(
                    [ FromQuery] int pageNumber = 1,
                    [FromQuery] int pageSize = 10,
                    [FromQuery] string? searchTerm = null)
        {
            var query = new UserQueryRequst
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            var response = await mediator.Send(query);
            return Ok(response);
        }
        // POST: api/admin/ContentReport
        [HttpGet("getfilteredcontent")]
        public async Task<IActionResult> GetAllContent(
         [FromQuery] int pageNumber = 1,
         [FromQuery] int pageSize = 10,
         [FromQuery] string? searchTerm = null)
        {
            var query = new ContentQueryRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            var response = await mediator.Send(query);
            return Ok(response);
        }
    }
}
