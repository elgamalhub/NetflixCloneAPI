using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetPaymentHistory;

public class GetPaymentHistoryQueryHandler
    : IRequestHandler<GetPaymentHistoryQuery, ApiResponse<List<PaymentHistoryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetPaymentHistoryQueryHandler> _logger;

    public GetPaymentHistoryQueryHandler(
  IUnitOfWork unitOfWork,
        ILogger<GetPaymentHistoryQueryHandler> logger)
 {
        _unitOfWork = unitOfWork;
 _logger = logger;
    }

    public async Task<ApiResponse<List<PaymentHistoryDto>>> Handle(
   GetPaymentHistoryQuery request,
   CancellationToken cancellationToken)
    {
     try
        {
     var payments = await _unitOfWork.PaymentRepository
  .GetUserPaymentsAsync(request.UserId, cancellationToken);

     var historyDtos = payments
     .OrderByDescending(p => p.CreatedAt)
          .Select(p => new PaymentHistoryDto
   {
     Id = p.Id,
        CreatedAt = p.CreatedAt,
      PaymentType = p.PaymentType.DisplayNameEn,
 TotalPrice = p.TotalPrice,
        Currency = p.Currency,
      Status = p.Status,
      PlanName = p.SubscriptionPlan?.DisplayName,
      TransactionId = p.TransactionId
    })
            .ToList();

     return ApiResponse<List<PaymentHistoryDto>>.Success(historyDtos);
        }
  catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment history for user {UserId}", request.UserId);
            return ApiResponse<List<PaymentHistoryDto>>.Failure(
       "SERVER_ERROR",
   "An error occurred while retrieving payment history.");
      }
    }
}
