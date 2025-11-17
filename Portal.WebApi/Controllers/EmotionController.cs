using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.EmotionQueries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmotionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmotionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all available emotions for reactions
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmotionDto>>> GetAllEmotions(
            CancellationToken cancellationToken = default)
        {
            var query = new GetAllEmotionsQuery();
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
    }
}
