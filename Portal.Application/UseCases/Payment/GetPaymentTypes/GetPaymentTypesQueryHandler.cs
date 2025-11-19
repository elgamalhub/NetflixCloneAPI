using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetPaymentTypes;

public class GetPaymentTypesQueryHandler
    : IRequestHandler<GetPaymentTypesQuery, ApiResponse<List<PaymentTypeDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetPaymentTypesQueryHandler> _logger;

    public GetPaymentTypesQueryHandler(
      IUnitOfWork unitOfWork,
        ILogger<GetPaymentTypesQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

 public async Task<ApiResponse<List<PaymentTypeDto>>> Handle(
        GetPaymentTypesQuery request,
        CancellationToken cancellationToken)
    {
        try
     {
        var types = await _unitOfWork.PaymentTypeRepository
            .GetActiveTypesAsync(cancellationToken);

    var typeDtos = types.Select(t => new PaymentTypeDto
        {
         Id = t.Id,
                Name = t.Name,
 DisplayNameEn = t.DisplayNameEn,
   DisplayNameAr = t.DisplayNameAr,
       DescriptionEn = t.DescriptionEn,
     DescriptionAr = t.DescriptionAr
         }).ToList();

            return ApiResponse<List<PaymentTypeDto>>.Success(typeDtos);
    }
        catch (Exception ex)
        {
     _logger.LogError(ex, "Error getting payment types");
    return ApiResponse<List<PaymentTypeDto>>.Failure(
     "SERVER_ERROR",
         "An error occurred while retrieving payment types.");
        }
    }
}
