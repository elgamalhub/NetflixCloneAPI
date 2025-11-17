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
        /// Add or update user's reaction to content
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AddOrUpdateReactionResult>> AddOrUpdateReaction(
            [FromBody] AddReactionRequest request,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new AddOrUpdateReactionCommand
            {
                ContentId = request.ContentId,
                UserId = userId,
                EmotionId = request.EmotionId
            };

            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Remove user's reaction from content
        /// </summary>
        [HttpDelete("{contentId}")]
        [Authorize]
        public async Task<ActionResult<RemoveReactionResult>> RemoveReaction(
            Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new RemoveReactionCommand
            {
                ContentId = contentId,
                UserId = userId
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
        /// Get current user's reaction to a specific content
        /// </summary>
        [HttpGet("content/{contentId}/my-reaction")]
        [Authorize]
        public async Task<ActionResult<UserReactionDto?>> GetMyReaction(
            Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var query = new GetUserReactionQuery
            {
                ContentId = contentId,
                UserId = userId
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
        public Guid EmotionId { get; init; }
    }
}
