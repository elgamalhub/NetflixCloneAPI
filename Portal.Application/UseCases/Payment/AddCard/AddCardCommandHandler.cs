using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.AddCard;

public class AddCardCommandHandler
    : IRequestHandler<AddCardCommand, ApiResponse<UserCardDto>>
{
 private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AddCardCommandHandler> _logger;

    public AddCardCommandHandler(
      IUnitOfWork unitOfWork,
        ILogger<AddCardCommandHandler> logger)
    {
      _unitOfWork = unitOfWork;
    _logger = logger;
    }

    public async Task<ApiResponse<UserCardDto>> Handle(
        AddCardCommand request,
        CancellationToken cancellationToken)
{
        try
        {
    // Validate card number (basic validation)
            if (request.CardNumber.Length < 13 || request.CardNumber.Length > 19)
      {
return ApiResponse<UserCardDto>.Failure(
           "INVALID_CARD",
             "Invalid card number.");
      }

            // Validate expiry date
          var now = DateTime.UtcNow;
 if (request.ExpiryYear < now.Year || 
     (request.ExpiryYear == now.Year && request.ExpiryMonth < now.Month))
            {
                return ApiResponse<UserCardDto>.Failure(
                 "CARD_EXPIRED",
         "Card has expired.");
      }

   // Detect card brand
            string brand = DetectCardBrand(request.CardNumber);

     // In production: Call payment gateway (Stripe/PayPal) to tokenize card
       // For now, we'll simulate tokenization
   string token = $"tok_{Guid.NewGuid():N}";

            // Get last 4 digits
   string last4 = request.CardNumber.Substring(request.CardNumber.Length - 4);

          // If set as default, unmark other cards
    if (request.SetAsDefault)
            {
      await _unitOfWork.UserCardRepository
        .UnmarkAllDefaultCardsAsync(request.UserId, cancellationToken);
        }

            // Create card entity
            var card = new UserCard
            {
  Id = Guid.NewGuid(),
        UserId = request.UserId,
 CardHolderName = request.CardHolderName,
        Last4Digits = last4,
                Brand = brand,
            ExpiryMonth = request.ExpiryMonth,
          ExpiryYear = request.ExpiryYear,
     Token = token,
         PaymentGateway = "Simulated", // In production: "Stripe", "PayPal", etc.
             IsDefault = request.SetAsDefault,
          IsActive = true,
       CreatedAt = DateTime.UtcNow,
         BillingAddressLine1 = request.BillingAddressLine1,
    BillingAddressLine2 = request.BillingAddressLine2,
        City = request.City,
 State = request.State,
        ZipCode = request.ZipCode,
  Country = request.Country
            };

      await _unitOfWork.UserCardRepository.AddAsync(card, cancellationToken);
      await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
        "Card added for user {UserId}, Brand: {Brand}, Last4: {Last4}",
 request.UserId, brand, last4);

       return ApiResponse<UserCardDto>.Success(
       new UserCardDto
      {
Id = card.Id,
         CardHolderName = card.CardHolderName,
     Last4Digits = card.Last4Digits,
         Brand = card.Brand,
               ExpiryMonth = card.ExpiryMonth,
       ExpiryYear = card.ExpiryYear,
  IsDefault = card.IsDefault,
    IsExpired = card.IsExpired,
             PaymentGateway = card.PaymentGateway
            });
      }
     catch (Exception ex)
        {
     _logger.LogError(ex, "Error adding card for user {UserId}", request.UserId);
        return ApiResponse<UserCardDto>.Failure(
     "SERVER_ERROR",
      "An error occurred while adding card.");
      }
    }

  private string DetectCardBrand(string cardNumber)
    {
      // Remove spaces and dashes
        cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

   // Detect brand by card number patterns
        if (cardNumber.StartsWith("4"))
            return "Visa";
        else if (cardNumber.StartsWith("5"))
  return "MasterCard";
        else if (cardNumber.StartsWith("3"))
            return "American Express";
 else if (cardNumber.StartsWith("6"))
      return "Discover";
        else
      return "Unknown";
    }
}
