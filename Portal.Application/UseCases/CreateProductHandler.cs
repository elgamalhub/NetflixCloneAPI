using Portal.Application.DTOs;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;

namespace Portal.Application.UseCases;

public class CreateProductHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductDto> HandleAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = new Product(dto.Name, dto.Description, dto.Price, dto.StockQuantity);
        
        await _unitOfWork.ProductRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto(
            product.Id,
     product.Name,
            product.Description,
        product.Price,
      product.StockQuantity,
  product.CreatedAt,
 product.UpdatedAt
   );
}
}

public class GetAllProductsHandler
{
    private readonly IUnitOfWork _unitOfWork;

 public GetAllProductsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.ProductRepository.GetAllAsync(cancellationToken);

        return products.Select(p => new ProductDto(
   p.Id,
            p.Name,
   p.Description,
            p.Price,
            p.StockQuantity,
        p.CreatedAt,
p.UpdatedAt
        ));
    }
}
