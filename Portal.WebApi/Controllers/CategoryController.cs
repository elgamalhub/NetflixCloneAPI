using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.CategoryCommands;
using Portal.Application.Queries.CategoriesQueries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediatr;
        public CategoryController(IMediator mediatr)
        {
            _mediatr = mediatr;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCategories()
        { 
            var categories = await _mediatr.Send(new GetAllCategoriesQuery());
            return Ok(categories);
        }
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            var category = await _mediatr.Send(new GetCategoryByIdQuery(id));
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        [HttpGet("filter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoriesByContentType(Guid contentTypeId)
        {
            var categories = await _mediatr.Send(new GetCategoriesByContentTypeQuery(contentTypeId));
            return Ok(categories);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID in URL does not match ID in body.");
            }
            var result = await _mediatr.Send(command);
            if (!result.IsSuccess)
            {
                if (result.Error.Code == "Not_Found")
                {
                    return NotFound(result.Error.Message);
                }
                return BadRequest(result.Error.Message);
            }
            return Ok(result.Value);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command)
        {
            var result = await _mediatr.Send(command);
            return CreatedAtAction(nameof(GetCategoryById), new { id = result.Id }, result.Value);
        }
        [HttpDelete]
        [Route("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var result = await _mediatr.Send(new DeleteCategoryCommand(id));
            if (!result.IsSuccess)
            {
                if (result.Error.Code == "Not_Found")
                {
                    return NotFound(result.Error.Message);
                }
                return BadRequest(result.Error.Message);
            }
            return Ok(result.Value);
        }
    }
}
