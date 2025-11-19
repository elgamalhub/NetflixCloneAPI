using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.ContentTypeQueries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentTypeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContentTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all content types
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ContentTypeDto>>> GetAllContentTypes(
            CancellationToken cancellationToken = default)
        {
            var query = new GetAllContentTypesQuery();
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
    }
}
