using MediatR;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.Content;
using Portal.Shared.Dtos;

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

        // -----------------------------------------
        // GET: api/Content/{id}
        // Get content by Id
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetContentByIdQuery(id));
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/MostWatched
        // Top N most watched
        [HttpGet("MostWatched")]
        public async Task<IActionResult> GetMostWatched([FromQuery] int top = 10, [FromQuery] int? lastDays = null)
        {
            var query = new GetMostWatchedContentQuery
            {
                Top = top,
                LastDays = lastDays
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/ByCategory/{categoryId}
        [HttpGet("ByCategory/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var result = await _mediator.Send(new GetContentByCategoryQuery { CategoryId = categoryId });
            return Ok(result);
        }

        // -----------------------------------------
        // GET: api/Content/ByType/{typeId}
        [HttpGet("ByType/{typeId:guid}")]
        public async Task<IActionResult> GetByType(Guid typeId)
        {
            var result = await _mediator.Send(new GetContentByTypeQuery { ContentTypeId = typeId });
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
    }
}