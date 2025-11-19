using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.UserReactionCommands;
using Portal.Application.Queries.ContentReactionsQueryies;
using System.Security.Claims;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReactionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReactionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Add or update profile's reaction to content
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AddOrUpdateReactionResult>> AddOrUpdateReaction(
            [FromBody] AddReactionRequest request,
            CancellationToken cancellationToken = default)
        {
            var command = new AddOrUpdateReactionCommand
            {
                ContentId = request.ContentId,
                ProfileId = request.ProfileId,  // Changed from UserId to ProfileId
                EmotionId = request.EmotionId
            };

            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Remove profile's reaction from content
        /// </summary>
        [HttpDelete]
        [Authorize]
        public async Task<ActionResult<RemoveReactionResult>> RemoveReaction(
            [FromQuery] Guid contentId,
            [FromQuery] Guid profileId,
            CancellationToken cancellationToken = default)
        {
            var command = new RemoveReactionCommand
            {
                ContentId = contentId,
                ProfileId = profileId  // Changed from UserId to ProfileId
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all reactions for a specific content
        /// </summary>
        [HttpGet("content/{contentId}")]
        public async Task<ActionResult<ContentReactionsDto>> GetContentReactions(
            Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var query = new GetContentReactionsQuery(contentId);
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get profile's reaction to a specific content
        /// </summary>
        [HttpGet("content/{contentId}/profile/{profileId}")]
        public async Task<ActionResult<UserReactionDto?>> GetProfileReaction(
            Guid contentId,
            Guid profileId,
            CancellationToken cancellationToken = default)
        {
            var query = new GetUserReactionQuery
            {
                ContentId = contentId,
                ProfileId = profileId  // Changed from UserId to ProfileId
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (result == null)
            {
                return NoContent();
            }

            return Ok(result);
        }
    }

    public record AddReactionRequest
    {
        public Guid ContentId { get; init; }
        public Guid ProfileId { get; init; }  // Changed from UserId
        public Guid EmotionId { get; init; }
    }
}
