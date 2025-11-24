using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessCardPayment;

public class ProcessCardPaymentCommandHandler
    : IRequestHandler<ProcessCardPaymentCommand, ApiResponse<ProcessCardPaymentResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProcessCardPaymentCommandHandler> _logger;

    // Stripe keys from environment variables
    private readonly string _stripePublishableKey = Environment.GetEnvironmentVariable("STRIPE_PUBLISHABLE_KEY") ?? string.Empty;
    private readonly string _stripeSecretKey = Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY") ?? string.Empty;
    private readonly string _stripeWebhookSecret = Environment.GetEnvironmentVariable("STRIPE_WEBHOOK_SECRET") ?? string.Empty;
    private readonly bool _stripeIsTestMode = Environment.GetEnvironmentVariable("STRIPE_IS_TEST_MODE") == "true";

    // Use the correct ProfileTypeId from SeedData
    private static readonly Guid AdultProfileTypeId = Guid.Parse("A1111111-1111-1111-1111-111111111111");

    public ProcessCardPaymentCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<ProcessCardPaymentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<ProcessCardPaymentResponseDto>> Handle(
        ProcessCardPaymentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Validate user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                return ApiResponse<ProcessCardPaymentResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // 2. Validate subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
                .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

            if (plan == null || !plan.IsActive)
            {
                return ApiResponse<ProcessCardPaymentResponseDto>.Failure(
                    "INVALID_PLAN",
                    "Selected subscription plan is not available.");
            }

            // 3. Get Card payment type
            var cardPaymentType = (await _unitOfWork.PaymentTypeRepository
                .FindAsync(pt => pt.Name == "Card" && pt.IsActive, cancellationToken))
                .FirstOrDefault();

            if (cardPaymentType == null)
            {
                return ApiResponse<ProcessCardPaymentResponseDto>.Failure(
                    "CARD_PAYMENT_NOT_AVAILABLE",
                    "Card payment is not available.");
            }

            // 4. Validate card details
            if (!ValidateCard(request.CardNumber, request.ExpiryMonth, request.ExpiryYear))
            {
                return ApiResponse<ProcessCardPaymentResponseDto>.Failure(
                    "INVALID_CARD",
                    "Invalid card details provided.");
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
                    if (offer.SubscriptionPlanId == null || offer.SubscriptionPlanId == plan.Id)
                    {
                        discountAmount = offer.CalculateDiscount(totalPrice);
                        offerId = offer.Id;
                        offer.IncrementUsage();
                        await _unitOfWork.OfferRepository.UpdateAsync(offer, cancellationToken);
                    }
                }
            }

            decimal finalPrice = totalPrice - discountAmount;

            // 7. Process card payment (simulate payment gateway integration)
            var cardBrand = GetCardBrand(request.CardNumber);
            var last4Digits = request.CardNumber.Substring(request.CardNumber.Length - 4);
            var transactionId = $"CARD-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            
            // In production: Call payment gateway API here (Stripe, PayPal, etc.)
            // For now, simulate successful payment
            
            UserCard? savedCard = null;

            // 8. Save card if requested
            if (request.SaveCard)
            {
                // In production: tokenize card with payment gateway
                var cardToken = GenerateCardToken(request.CardNumber);

                savedCard = new UserCard
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    CardHolderName = request.CardHolderName,
                    Last4Digits = last4Digits,
                    Brand = cardBrand,
                    ExpiryMonth = request.ExpiryMonth,
                    ExpiryYear = request.ExpiryYear,
                    Token = cardToken,
                    PaymentGateway = "Simulated", // Replace with actual gateway
                    IsDefault = true, // First card is default
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    BillingAddressLine1 = request.BillingAddressLine1,
                    BillingAddressLine2 = request.BillingAddressLine2,
                    City = request.City,
                    State = request.State,
                    ZipCode = request.ZipCode,
                    Country = request.Country
                };

                await _unitOfWork.UserCardRepository.AddAsync(savedCard, cancellationToken);
            }

            // 9. Create payment record
            var payment = new Domain.Entities.Payment
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                PaymentTypeId = cardPaymentType.Id,
                UserCardId = savedCard?.Id,
                SubscriptionPlanId = plan.Id,
                OfferId = offerId,
                TotalPrice = finalPrice,
                Currency = plan.Currency,
                Status = "Completed",
                TransactionId = transactionId,
                PaymentMethod = $"{cardBrand} ****{last4Digits}",
                PaymentGateway = "Simulated", // Replace with actual gateway
                CreatedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow,
                MetaData = $"Card payment: {cardBrand} ending in {last4Digits}"
            };

            await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);

            // 10. Activate subscription
            await ActivateUserSubscriptionAsync(user, plan, cancellationToken);

            // 11. Create default profile
            var profileCreated = await CreateDefaultProfileAsync(user, cancellationToken);

            // 12. Mark registration as completed
            user.MarkPaymentCompleted();
            user.HasCompletedOnboarding = true;
            
            // Update registration progress
            var registrationProgress = await _unitOfWork.UserRegistrationProgressRepository
                .GetByUserIdAsync(user.Id, cancellationToken);
            
            if (registrationProgress != null)
            {
                registrationProgress.MarkPaymentCompleted(transactionId);
            }

            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Card payment completed for user {UserId}, subscription activated, profile created",
                user.Id);

            return ApiResponse<ProcessCardPaymentResponseDto>.Success(
                new ProcessCardPaymentResponseDto
                {
                    PaymentId = payment.Id,
                    UserCardId = savedCard?.Id,
                    Status = payment.Status,
                    Amount = finalPrice,
                    Currency = plan.Currency,
                    CardBrand = cardBrand,
                    Last4Digits = last4Digits,
                    TransactionId = transactionId,
                    Message = "Card payment processed successfully! Your subscription is now active.",
                    SubscriptionActivated = true,
                    ProfileCreated = profileCreated,
                    CardSaved = savedCard != null
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing card payment for user {UserId}", request.UserId);
            return ApiResponse<ProcessCardPaymentResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing card payment.");
        }
    }

    private bool ValidateCard(string cardNumber, int expiryMonth, int expiryYear)
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 13 || cardNumber.Length > 19)
            return false;

        if (expiryMonth < 1 || expiryMonth > 12)
            return false;

        if (expiryYear < DateTime.UtcNow.Year)
            return false;

        if (expiryYear == DateTime.UtcNow.Year && expiryMonth < DateTime.UtcNow.Month)
            return false;

        // Luhn algorithm for card number validation
        return IsValidLuhn(cardNumber);
    }

    private bool IsValidLuhn(string cardNumber)
    {
        int sum = 0;
        bool alternate = false;

        for (int i = cardNumber.Length - 1; i >= 0; i--)
        {
            if (!char.IsDigit(cardNumber[i]))
                return false;

            int n = int.Parse(cardNumber[i].ToString());

            if (alternate)
            {
                n *= 2;
                if (n > 9)
                    n -= 9;
            }

            sum += n;
            alternate = !alternate;
        }

        return (sum % 10 == 0);
    }

    private string GetCardBrand(string cardNumber)
    {
        // Remove spaces and dashes
        cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

        if (cardNumber.StartsWith("4"))
            return "Visa";
        else if (cardNumber.StartsWith("5"))
            return "MasterCard";
        else if (cardNumber.StartsWith("37") || cardNumber.StartsWith("34"))
            return "American Express";
        else if (cardNumber.StartsWith("6"))
            return "Discover";
        else
            return "Unknown";
    }

    private string GenerateCardToken(string cardNumber)
    {
        // In production: Call payment gateway API to tokenize card
        // For now, generate a mock token
        return $"tok_{Guid.NewGuid().ToString().Replace("-", "")}";
    }

    private async Task ActivateUserSubscriptionAsync(
        User user,
        SubscriptionPlan plan,
        CancellationToken cancellationToken)
    {
        // Cancel existing subscription if any
        var existingSubscription = await _unitOfWork.UserSubscriptionRepository
            .GetActiveSubscriptionAsync(user.Id, cancellationToken);

        if (existingSubscription != null)
        {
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
    }

    private async Task<bool> CreateDefaultProfileAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Creating default profile for user {UserId}", user.Id);

            // Verify ProfileType exists
            var profileType = await _unitOfWork.ProfileTypeRepository
                .GetByIdAsync(AdultProfileTypeId, cancellationToken);

            if (profileType == null)
            {
                _logger.LogError("ProfileType {ProfileTypeId} not found in database. Please run database migration/seeding.", 
                    AdultProfileTypeId);
                return false;
            }

            // Check if user already has a profile
            var existingProfiles = await _unitOfWork.ProfileRepository
                .FindAsync(p => p.UserId == user.Id, cancellationToken);

            if (existingProfiles.Any())
            {
                _logger.LogInformation("User {UserId} already has {Count} profile(s)", 
                    user.Id, existingProfiles.Count());
                return false;
            }

            // Create default adult profile using the correct ProfileTypeId
            var profileName = user.Email.Split('@')[0];
            var defaultProfile = new Domain.Entities.Profile(
                userId: user.Id,
                name: profileName,
                profileTypeId: AdultProfileTypeId,
                avatarUrl: "/avatars/default-adult.png"
            );

            await _unitOfWork.ProfileRepository.AddAsync(defaultProfile, cancellationToken);
            
            _logger.LogInformation("Created default profile {ProfileId} with name '{ProfileName}' for user {UserId}", 
                defaultProfile.Id, profileName, user.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating default profile for user {UserId}. Exception: {Message}", 
                user.Id, ex.Message);
            
            if (ex.InnerException != null)
            {
                _logger.LogError("Inner exception in CreateDefaultProfileAsync: {InnerMessage}", 
                    ex.InnerException.Message);
            }
            
            // Don't throw - allow payment to complete even if profile creation fails
            return false;
        }
    }
}
