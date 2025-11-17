using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.UserListComands;
using Portal.Application.Queries.ContentReactionsQueryies;
using Portal.Application.Queries.UserListQueries;
using System.Security.Claims;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserListController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserListController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all lists for the current user
        /// </summary>
        [HttpGet("my-lists")]
        public async Task<ActionResult<List<UserListSummaryDto>>> GetMyLists(
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var query = new GetUserListsQuery(userId);
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get contents of a specific list
        /// </summary>
        [HttpGet("{listId}")]
        public async Task<ActionResult<UserListDetailsDto>> GetListContents(
            Guid listId,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? userId = null;

            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            try
            {
                var query = new GetListContentsQuery
                {
                    ListId = listId,
                    RequestingUserId = userId
                };

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    return NotFound(new { message = "List not found" });
                }

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        /// <summary>
        /// Create a new list
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CreateUserListResult>> CreateList(
            [FromBody] CreateListRequest request,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new CreateUserListCommand
            {
                UserId = userId,
                NameEn = request.NameEn,
                NameAr = request.NameAr,
                DescriptionEn = request.DescriptionEn,
                DescriptionAr = request.DescriptionAr,
                IsPublic = request.IsPublic
            };

            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetListContents), new { listId = result.ListId }, result);
        }

        /// <summary>
        /// Update a list
        /// </summary>
        [HttpPut("{listId}")]
        public async Task<ActionResult<UpdateUserListResult>> UpdateList(
            Guid listId,
            [FromBody] UpdateListRequest request,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new UpdateUserListCommand
            {
                ListId = listId,
                UserId = userId,
                NameEn = request.NameEn,
                NameAr = request.NameAr,
                DescriptionEn = request.DescriptionEn,
                DescriptionAr = request.DescriptionAr,
                IsPublic = request.IsPublic
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a list
        /// </summary>
        [HttpDelete("{listId}")]
        public async Task<ActionResult<DeleteUserListResult>> DeleteList(
            Guid listId,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new DeleteUserListCommand
            {
                ListId = listId,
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
        /// Add content to a list
        /// </summary>
        [HttpPost("{listId}/items")]
        public async Task<ActionResult<AddContentToListResult>> AddContentToList(
            Guid listId,
            [FromBody] AddContentRequest request,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            try
            {
                var command = new AddContentToListCommand
                {
                    ListId = listId,
                    UserId = userId,
                    ContentId = request.ContentId,
                    Notes = request.Notes
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
        }

        /// <summary>
        /// Remove content from a list
        /// </summary>
        [HttpDelete("{listId}/items/{contentId}")]
        public async Task<ActionResult<RemoveContentFromListResult>> RemoveContentFromList(
            Guid listId,
            Guid contentId,
            CancellationToken cancellationToken = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user authentication" });
            }

            var command = new RemoveContentFromListCommand
            {
                ListId = listId,
                UserId = userId,
                ContentId = contentId
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
    public record CreateListRequest
    {
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
        public bool IsPublic { get; init; } = false;
    }

    public record UpdateListRequest
    {
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
        public bool IsPublic { get; init; }
    }

    public record AddContentRequest
    {
        public Guid ContentId { get; init; }
        public string? Notes { get; init; }
    }
}
