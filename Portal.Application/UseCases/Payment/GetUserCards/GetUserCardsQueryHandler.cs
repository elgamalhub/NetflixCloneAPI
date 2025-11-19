using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetUserCards;

public class GetUserCardsQueryHandler
    : IRequestHandler<GetUserCardsQuery, ApiResponse<List<UserCardDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetUserCardsQueryHandler> _logger;

    public GetUserCardsQueryHandler(
   IUnitOfWork unitOfWork,
     ILogger<GetUserCardsQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<List<UserCardDto>>> Handle(
        GetUserCardsQuery request,
   CancellationToken cancellationToken)
    {
  try
     {
      var cards = await _unitOfWork.UserCardRepository
          .GetActiveCardsAsync(request.UserId, cancellationToken);

      var cardDtos = cards.Select(c => new UserCardDto
    {
            Id = c.Id,
         CardHolderName = c.CardHolderName,
   Last4Digits = c.Last4Digits,
       Brand = c.Brand,
    ExpiryMonth = c.ExpiryMonth,
 ExpiryYear = c.ExpiryYear,
                IsDefault = c.IsDefault,
   IsExpired = c.IsExpired,
    PaymentGateway = c.PaymentGateway
   }).ToList();

      return ApiResponse<List<UserCardDto>>.Success(cardDtos);
  }
        catch (Exception ex)
  {
      _logger.LogError(ex, "Error getting cards for user {UserId}", request.UserId);
  return ApiResponse<List<UserCardDto>>.Failure(
      "SERVER_ERROR",
      "An error occurred while retrieving cards.");
        }
    }
}
