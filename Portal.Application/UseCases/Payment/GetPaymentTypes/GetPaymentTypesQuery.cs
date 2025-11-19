using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetPaymentTypes;

public class GetPaymentTypesQuery : IRequest<ApiResponse<List<PaymentTypeDto>>>
{
}

public class PaymentTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string DisplayNameEn { get; set; } = null!;
    public string DisplayNameAr { get; set; } = null!;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
}
