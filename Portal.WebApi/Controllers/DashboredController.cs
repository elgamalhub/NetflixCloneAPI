using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.AdminQuries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboredController : ControllerBase
    {
        private readonly IMediator mediator;
        public DashboredController( IMediator _mediator)
        {
            mediator = _mediator;
            
        }

        [HttpGet("dashbored")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var query = new DashbordQueryRequst();

            var result = await mediator.Send(query);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }








    }
}
