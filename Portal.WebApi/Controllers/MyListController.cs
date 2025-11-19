using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.ProfileSavedContentCommands;
using Portal.Application.Queries.SavedContentQueries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MyListController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MyListController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get My List for a profile
        /// </summary>
        [HttpGet("{profileId}")]
        public async Task<ActionResult<List<SavedContentDto>>> GetMyList(
            Guid profileId,
            CancellationToken cancellationToken = default)
        {
            var query = new GetMyListQuery(profileId);
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Add content to My List
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AddToMyListResult>> AddToMyList(
            [FromBody] AddToMyListRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var command = new AddToMyListCommand
                {
                    ProfileId = request.ProfileId,
                    ContentId = request.ContentId
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Remove content from My List
        /// </summary>
        [HttpDelete]
        public async Task<ActionResult<RemoveFromMyListResult>> RemoveFromMyList(
            [FromQuery] Guid profileId,
            [FromQuery] Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var command = new RemoveFromMyListCommand
            {
                ProfileId = profileId,
                ContentId = contentId
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Check if content is in My List
        /// </summary>
        [HttpGet("{profileId}/check/{contentId}")]
        public async Task<ActionResult<bool>> IsInMyList(
            Guid profileId,
            Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var query = new GetMyListQuery(profileId);
            var result = await _mediator.Send(query, cancellationToken);

            var isInList = result.Any(sc => sc.ContentId == contentId);
            return Ok(new { isInList });
        }
    }
    public record AddToMyListRequest
    {
        public Guid ProfileId { get; init; }
        public Guid ContentId { get; init; }
    }
}
