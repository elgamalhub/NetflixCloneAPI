using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetPaymentHistory;

public class GetPaymentHistoryQuery : IRequest<ApiResponse<List<PaymentHistoryDto>>>
{
    public Guid UserId { get; set; }
}
