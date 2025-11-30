using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.ContentViewCommands;
using Portal.Application.Queries.ContentViewQueries;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        /// <summary>
        /// Record a new content view
        /// </summary>
        [HttpPost("ViewContent")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ViewContent([FromBody] AddContentViewCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);

                if (result)
                    return Ok(ApiResponse<bool>.Success(true));

                return BadRequest(ApiResponse<bool>.Failure("CONTENT_VIEW_FAILED", "Failed to record content view"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<bool>.Failure("VALIDATION_ERROR", ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<bool>.Failure("CONTENT_VIEW_ERROR", ex.Message));
            }
        }

        /// <summary>
        /// Update an existing content view (e.g., update watch duration or completion status)
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateContentView(Guid id, [FromBody] UpdateContentViewCommand command)
        {
            // Ensure URL ID matches body ID
            if (id != command.Id)
            {
                return BadRequest(ApiResponse<bool>.Failure(
                    "ID_MISMATCH",
                    "URL ID and body ID do not match"));
            }

            try
            {
                var result = await _mediator.Send(command);

                if (result)
                    return Ok(ApiResponse<bool>.Success(true));

                return BadRequest(ApiResponse<bool>.Failure("UPDATE_FAILED", "Failed to update content view"));
            }
            catch (ArgumentException ex)
            {
                return NotFound(ApiResponse<bool>.Failure("CONTENT_VIEW_NOT_FOUND", ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<bool>.Failure("UPDATE_ERROR", ex.Message));
            }
        }

        /// <summary>
        /// Get content views by ProfileId and optionally by ContentId
        /// </summary>
        /// <param name="profileId">Required: Profile ID</param>
        /// <param name="contentId">Optional: Content ID to filter specific content</param>
        [HttpGet("Profile/{profileId}")]
        [ProducesResponseType(typeof(ApiResponse<List<ContentViewDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<ContentViewDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetContentViews(Guid profileId, [FromQuery] Guid? contentId = null)
        {
            try
            {
                var query = new GetContentViewsQuery(profileId, contentId);
                var result = await _mediator.Send(query);

                if (result == null || result.Count == 0)
                    return Ok(ApiResponse<List<ContentViewDto>>.Success(new List<ContentViewDto>()));

                // Map to DTOs
                var dtos = result.Select(cv => new ContentViewDto
                {
                    Id = cv.Id,
                    ContentId = cv.ContentId,
                    ProfileId = cv.ProfileId,
                    WatchedAt = cv.WatchedAt,
                    WatchDuration = cv.WatchDuration,
                    IsCompleted = cv.IsCompleted
                }).ToList();

                return Ok(ApiResponse<List<ContentViewDto>>.Success(dtos));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<ContentViewDto>>.Failure("GET_CONTENT_VIEWS_ERROR", ex.Message));
            }
        }

        /// <summary>
        /// Get a specific content view by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ContentViewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ContentViewDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetContentViewById(Guid id)
        {
            try
            {
                var query = new GetContentViewByIdQuery(id);
                var result = await _mediator.Send(query);

                if (result == null)
                    return NotFound(ApiResponse<ContentViewDto>.Failure("CONTENT_VIEW_NOT_FOUND", "Content view not found"));

                var dto = new ContentViewDto
                {
                    Id = result.Id,
                    ContentId = result.ContentId,
                    ProfileId = result.ProfileId,
                    WatchedAt = result.WatchedAt,
                    WatchDuration = result.WatchDuration,
                    IsCompleted = result.IsCompleted
                };

                return Ok(ApiResponse<ContentViewDto>.Success(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<ContentViewDto>.Failure("GET_CONTENT_VIEW_ERROR", ex.Message));
            }
        }
    }
}