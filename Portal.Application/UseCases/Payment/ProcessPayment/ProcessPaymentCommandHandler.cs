using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessPayment;

public class ProcessPaymentCommandHandler
    : IRequestHandler<ProcessPaymentCommand, ApiResponse<PaymentResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProcessPaymentCommandHandler> _logger;

    public ProcessPaymentCommandHandler(
   IUnitOfWork unitOfWork,
        ILogger<ProcessPaymentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<PaymentResponseDto>> Handle(
        ProcessPaymentCommand request,
        CancellationToken cancellationToken)
    {
        try
     {
   // 1. Get user
  var user = await _unitOfWork.UserRepository
         .GetByIdAsync(request.UserId, cancellationToken);

       if (user == null)
        {
    return ApiResponse<PaymentResponseDto>.Failure(
     "USER_NOT_FOUND",
    "User not found.");
            }

  // 2. Get subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
     .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

   if (plan == null || !plan.IsActive)
          {
   return ApiResponse<PaymentResponseDto>.Failure(
         "INVALID_PLAN",
       "Selected subscription plan is not available.");
       }

  // 3. Get payment type
       var paymentType = await _unitOfWork.PaymentTypeRepository
          .GetByIdAsync(request.PaymentTypeId, cancellationToken);

      if (paymentType == null || !paymentType.IsActive)
      {
   return ApiResponse<PaymentResponseDto>.Failure(
 "INVALID_PAYMENT_TYPE",
  "Selected payment type is not available.");
     }

            // 4. Validate card if payment type is Card
        UserCard? selectedCard = null;
            if (paymentType.Name == "Card")
       {
            if (!request.UserCardId.HasValue)
     {
  return ApiResponse<PaymentResponseDto>.Failure(
        "CARD_REQUIRED",
             "Card selection is required for card payments.");
   }

      selectedCard = await _unitOfWork.UserCardRepository
     .GetByIdAsync(request.UserCardId.Value, cancellationToken);

     if (selectedCard == null || selectedCard.UserId != user.Id || !selectedCard.IsActive || selectedCard.IsExpired)
 {
     return ApiResponse<PaymentResponseDto>.Failure(
  "INVALID_CARD",
          "Selected card is not valid.");
 }
     }

  // 5. Calculate total price
    decimal totalPrice = plan.MonthlyPrice;
    decimal discountAmount = 0;
      Guid? offerId = null;

        // 6. Apply offer/discount if provided
 if (!string.IsNullOrWhiteSpace(request.OfferCode))
{
      var offer = await _unitOfWork.OfferRepository
      .GetByCodeAsync(request.OfferCode, cancellationToken);

     if (offer != null && offer.IsValid())
      {
  // Check if offer is applicable to this plan
if (offer.SubscriptionPlanId == null || offer.SubscriptionPlanId == plan.Id)
   {
       discountAmount = offer.CalculateDiscount(totalPrice);
offerId = offer.Id;

  // Increment offer usage
offer.IncrementUsage();
   await _unitOfWork.OfferRepository.UpdateAsync(offer, cancellationToken);
    }
   }
         }

      decimal finalPrice = totalPrice - discountAmount;

 // 7. Create payment record
            var payment = new Domain.Entities.Payment
   {
         Id = Guid.NewGuid(),
  UserId = user.Id,
    PaymentTypeId = paymentType.Id,
      UserCardId = selectedCard?.Id, // Link to card if card payment
   SubscriptionPlanId = plan.Id,
      OfferId = offerId,
        TotalPrice = finalPrice,
      Currency = plan.Currency,
 Status = paymentType.Name == "Cash" ? "Pending" : "Processing",
  PaymentMethod = paymentType.Name == "Card" && selectedCard != null 
           ? $"{selectedCard.Brand} ****{selectedCard.Last4Digits}"
   : paymentType.Name,
   PaymentGateway = paymentType.Name == "Card" && selectedCard != null
 ? selectedCard.PaymentGateway
         : null,
    CreatedAt = DateTime.UtcNow,
       MetaData = request.Notes
            };

       await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);

      // 8. If cash payment, mark as pending (requires manual confirmation)
       // If card payment, mark as processing (would integrate with payment gateway)
      if (paymentType.Name == "Cash")
          {
   // Cash payment stays pending until staff confirms
     _logger.LogInformation(
     "Cash payment created for user {UserId}, awaiting confirmation",
         user.Id);
         }
     else if (paymentType.Name == "Card")
        {
        // In production: Call payment gateway API here
    // For now, simulate immediate success
  payment.MarkAsCompleted($"CARD-{payment.Id}");
 await _unitOfWork.PaymentRepository.UpdateAsync(payment, cancellationToken);

// Activate subscription
  await ActivateUserSubscriptionAsync(user, plan, cancellationToken);
       
      // Mark user as having completed payment
         user.MarkPaymentCompleted();
user.HasCompletedOnboarding = true; // NOW complete onboarding after payment
     await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
     
       _logger.LogInformation(
  "Card payment completed for user {UserId}, subscription activated, onboarding completed",
   user.Id);
     }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

    _logger.LogInformation(
    "Payment created for user {UserId}, Plan: {PlanName}, Amount: {Amount}, Type: {PaymentType}",
       user.Id, plan.Name, finalPrice, paymentType.Name);

            return ApiResponse<PaymentResponseDto>.Success(
    new PaymentResponseDto
  {
      PaymentId = payment.Id,
           Status = payment.Status,
        TotalPrice = totalPrice,
  DiscountAmount = discountAmount > 0 ? discountAmount : null,
         FinalPrice = finalPrice,
      TransactionId = payment.TransactionId,
        Message = paymentType.Name == "Cash" 
 ? "Cash payment recorded. Please complete payment to activate subscription."
        : paymentType.Name == "Card"
 ? "Card payment processed successfully. Your subscription is now active!"
 : "Payment is being processed.",
      PaymentUrl = null
  });
        }
        catch (Exception ex)
{
            _logger.LogError(ex, "Error processing payment for user {UserId}", request.UserId);
     return ApiResponse<PaymentResponseDto>.Failure(
     "SERVER_ERROR",
    "An error occurred while processing payment.");
        }
    }

    private async Task ActivateUserSubscriptionAsync(
        User user,
     SubscriptionPlan plan,
     CancellationToken cancellationToken)
  {
        // Create or update user subscription
   var existingSubscription = await _unitOfWork.UserSubscriptionRepository
  .GetActiveSubscriptionAsync(user.Id, cancellationToken);

        if (existingSubscription != null)
  {
       // Cancel existing subscription
  existingSubscription.IsActive = false;
    existingSubscription.Status = "Cancelled";
  existingSubscription.CancelledAt = DateTime.UtcNow;
     await _unitOfWork.UserSubscriptionRepository.UpdateAsync(existingSubscription, cancellationToken);
     }

   // Create new subscription
        var subscription = new UserSubscription
{
            Id = Guid.NewGuid(),
            UserId = user.Id,
    SubscriptionPlanId = plan.Id,
  StartDate = DateTime.UtcNow,
        EndDate = DateTime.UtcNow.AddMonths(1),
            IsActive = true,
    Status = "Active",
        CreatedAt = DateTime.UtcNow
        };

    await _unitOfWork.UserSubscriptionRepository.AddAsync(subscription, cancellationToken);

      // Update user's current plan
        user.CurrentSubscriptionPlanId = plan.Id;
   user.HasCompletedOnboarding = true;
        await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
    }
}
