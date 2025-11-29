using MediatR;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.Content;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Entities;
using Portal.Shared.Dtos;
using Portal.Shared.DTOs;

namespace Portal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // -----------------------------------------
        // GET: api/Content
        // List all content with pagination + search + sort
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            var result = await _mediator.Send(new GetAllContentQuery { Filter = filter });
            return Ok(result);
        }

        /// <summary>
        /// Get all content with optional filtering by content type
        /// </summary>
        [HttpGet("byProfileId")]
        public async Task<ActionResult<GetAllContentByBrofileIDResult>> GetAllContentByBrofileID(
            [FromQuery] Guid? contentTypeId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var query = new GetAllContentByBrofileIDQuery
            {
                ContentTypeId = contentTypeId,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// filter content based on profile, content type, and categories with pagination
        [HttpGet("filtered")]
        [ProducesResponseType(typeof(ApiResponse<GetFilteredContentResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<GetFilteredContentResult>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<GetFilteredContentResult>>> GetFilteredContent(
            [FromQuery] Guid? profileId,
            [FromQuery] Guid? contentTypeId,
            [FromQuery] List<Guid>? categoryIds,
            [FromQuery] int? releaseYear,
            [FromQuery] string? sortBy,
            [FromQuery] Guid? languageId,
            [FromQuery] string? languageType,
            [FromQuery] string? restrictedKeywords,
            [FromQuery] bool useProfileRestrictions = true,
            [FromQuery] string? availabilityFilter = "available",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            // Validation
            if (pageNumber < 1)
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_PAGE_NUMBER",
                    "Page number must be greater than 0"));
            }

            if (pageSize < 1 || pageSize > 100)
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_PAGE_SIZE",
                    "Page size must be between 1 and 100"));
            }

            if (releaseYear.HasValue && (releaseYear < 1900 || releaseYear > DateTime.Now.Year + 10))
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_RELEASE_YEAR",
                    "Release year must be between 1900 and current year + 10"));
            }

            var validSortOptions = new[] { "title_asc", "title_desc", "a-z", "z-a", "release_date_asc", "release_date_desc", "newest", "oldest" };
            if (!string.IsNullOrEmpty(sortBy) && !validSortOptions.Contains(sortBy.ToLower()))
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_SORT_BY",
                    $"Valid sort options are: {string.Join(", ", validSortOptions)}"));
            }

            var validLanguageTypes = new[] { "Original", "Dubbed", "Subtitled" };
            if (!string.IsNullOrEmpty(languageType) && !validLanguageTypes.Contains(languageType, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_LANGUAGE_TYPE",
                    $"Valid language types are: {string.Join(", ", validLanguageTypes)}"));
            }

            var validAvailabilityFilters = new[] { "available", "upcoming", "all" };
            if (!string.IsNullOrEmpty(availabilityFilter) && !validAvailabilityFilters.Contains(availabilityFilter.ToLower()))
            {
                return BadRequest(ApiResponse<GetFilteredContentResult>.Failure(
                    "INVALID_AVAILABILITY_FILTER",
                    $"Valid availability filters are: {string.Join(", ", validAvailabilityFilters)}"));
            }

            List<string>? restrictedKeywordsList = null;
            if (!string.IsNullOrWhiteSpace(restrictedKeywords))
            {
                restrictedKeywordsList = restrictedKeywords
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(k => k.Trim())
                    .Where(k => !string.IsNullOrWhiteSpace(k))
                    .ToList();
            }

            var query = new GetFilteredContentQuery
            {
                ProfileId = profileId,
                ContentTypeId = contentTypeId,
                CategoryIds = categoryIds,
                ReleaseYear = releaseYear,
                SortBy = sortBy,
                LanguageId = languageId,
                LanguageType = languageType,
                RestrictedKeywords = restrictedKeywordsList,
                UseProfileRestrictions = useProfileRestrictions,
                AvailabilityFilter = availabilityFilter,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<GetFilteredContentResult>.Success(result));
        }


        // -----------------------------------------
        // GET: api/Content/{id}
        // Get content by Id
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetContentByIdQuery(id));
            if(result == null)
                return NotFound();
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/Trending
        // Top N trending
        [HttpGet("TrendingContent")]
        public async Task<IActionResult> GetTrendingContent(int top=10,int lastdays = 10)
        {
            var query = new GetMostWatchedContentQuery
            {
                Top = top,
                LastDays = lastdays
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/TrendingByProfile
        [HttpGet("TrendingByProfile")]
        public async Task<IActionResult> GetTrendingContentByProfile(
            [FromQuery] int? lastDays,
            [FromQuery] int top = 10,
            [FromQuery] Guid? profileId = null,
            CancellationToken cancellationToken = default)
        {
            var query = new GetTrendingContentByProfileQuery
            {
                Top = top,
                LastDays = lastDays,
                ProfileId = profileId
            };

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }




        // -----------------------------------------
        // GET: api/Content/ByCategory/{categoryId}
        [HttpGet("ByCategory/{categoryId:guid}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId, int pageCount = 1, int pagesize = 10)
        {
            var result = await _mediator.Send(new GetContentByCategoryQuery { 
                
                CategoryId = categoryId,
                PageCount = pageCount,
                PageSize = pagesize
            });
            return Ok(result);
        }


        // -----------------------------------------
        // GET: api/Content/ByType/{typeId}
        [HttpGet("ByType/{typeId:guid}")]
        public async Task<IActionResult> GetByType(Guid typeId,int pageCount=1,int pagesize=10)
        {
            var result = await _mediator.Send(new GetContentByTypeQuery { 
                ContentTypeId = typeId,
                PageCount = pageCount,
                PageSize = pagesize
            });
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/SeriesSeasons/{seriesId}
        // Get all seasons + episodes for a series
        //[HttpGet("SeriesSeasons/{seriesId:guid}")]
        //public async Task<IActionResult> GetSeriesSeasons(Guid seriesId)
        //{
        //    var result = await _mediator.Send(new GetSeriesSeasonsQuery(seriesId));
        //    return Ok(result);
        //}
        // create content
        [HttpPost]
        public async Task<IActionResult> CreateContent([FromBody] CreateContentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        // update content
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateContent(Guid id, [FromBody] UpdateContentCommand command)
        {
            if (id != command.Id)
                return BadRequest("URL id and body id do not match.");

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        //delete content
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteContent(Guid id)
        {
            var result = await _mediator.Send(new DeleteContentCommand(id));
            return Ok(result);
        }
    }
}