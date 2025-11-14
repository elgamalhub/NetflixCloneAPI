using Microsoft.AspNetCore.Mvc;
using Portal.Application.DTOs;
using Portal.Application.UseCases;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly GetAllProductsHandler _getAllProductsHandler;

    public ProductsController(
        CreateProductHandler createProductHandler,
        GetAllProductsHandler getAllProductsHandler)
    {
  _createProductHandler = createProductHandler;
        _getAllProductsHandler = getAllProductsHandler;
 }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
   var products = await _getAllProductsHandler.HandleAsync(cancellationToken);
     return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductDto dto,
      CancellationToken cancellationToken)
    {
        try
     {
            var product = await _createProductHandler.HandleAsync(dto, cancellationToken);
      return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
        }
        catch (ArgumentException ex)
   {
 return BadRequest(new { error = ex.Message });
        }
    }
}
