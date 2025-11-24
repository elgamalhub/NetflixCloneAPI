using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Stripe;
using Stripe.Checkout;

namespace Portal.Infrastructure.Services;

public class StripeService : IStripeService
{
    private readonly StripeSettings _stripeSettings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StripeService> _logger;

    public StripeService(
        IOptions<StripeSettings> stripeSettings,
        IUnitOfWork unitOfWork,
        ILogger<StripeService> logger)
    {
        _stripeSettings = stripeSettings.Value;
        _unitOfWork = unitOfWork;
        _logger = logger;

        // Set Stripe API key from settings
        StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        
        _logger.LogInformation("Stripe configured with test mode: {IsTestMode}", _stripeSettings.IsTestMode);
    }

    public async Task<(string CheckoutUrl, decimal Amount, string Currency)> CreateCheckoutSessionAsync(
        Guid subscriptionPlanId,
        string? offerCode,
        string successUrl,
        string cancelUrl,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating Stripe checkout session for user {UserId}, plan {PlanId}", userId, subscriptionPlanId);

            // 1. Get user
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                throw new ArgumentException("User not found", nameof(userId));
            }

            // 2. Get subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository.GetByIdAsync(subscriptionPlanId, cancellationToken);
            if (plan == null || !plan.IsActive)
            {
                throw new ArgumentException("Subscription plan not found or inactive", nameof(subscriptionPlanId));
            }

            // 3. Calculate amount (apply offer if provided)
            decimal amount = plan.MonthlyPrice;
            decimal discountAmount = 0;
            Guid? offerId = null;

            if (!string.IsNullOrWhiteSpace(offerCode))
            {
                var offer = await _unitOfWork.OfferRepository.GetByCodeAsync(offerCode, cancellationToken);
                if (offer != null && offer.IsValid())
                {
                    if (offer.SubscriptionPlanId == null || offer.SubscriptionPlanId == plan.Id)
                    {
                        discountAmount = offer.CalculateDiscount(amount);
                        offerId = offer.Id;
                        _logger.LogInformation("Applied offer {OfferCode}, discount: {DiscountAmount}", offerCode, discountAmount);
                    }
                }
            }

            decimal finalAmount = amount - discountAmount;

            // 4. Create payment log entry
            var paymentLog = new PaymentLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PaymentGateway = "Stripe",
                PaymentMethod = "Card",
                Status = "Initiated",
                Amount = amount,
                Currency = plan.Currency,
                SubscriptionPlanId = subscriptionPlanId,
                OfferId = offerId,
                DiscountAmount = discountAmount,
                FinalAmount = finalAmount,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.PaymentLogRepository.AddAsync(paymentLog, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Create Stripe checkout session
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = plan.Currency.ToLower(),
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = plan.DisplayName,
                                Description = plan.DescriptionEn,
                            },
                            UnitAmount = (long)(finalAmount * 100), // Stripe uses cents
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                ClientReferenceId = userId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    { "user_id", userId.ToString() },
                    { "subscription_plan_id", subscriptionPlanId.ToString() },
                    { "payment_log_id", paymentLog.Id.ToString() },
                    { "offer_id", offerId?.ToString() ?? "" }
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options, cancellationToken: cancellationToken);

            // 6. Update payment log with session ID
            paymentLog.SessionId = session.Id;
            paymentLog.Status = "Processing";
            await _unitOfWork.PaymentLogRepository.UpdateAsync(paymentLog, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Stripe checkout session created: {SessionId}", session.Id);

            return (session.Url, finalAmount, plan.Currency);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Stripe checkout session for user {UserId}", userId);
            throw;
        }
    }

    public async Task<(bool IsSuccess, string Message, Guid? SubscriptionId, string? TransactionId)> HandleCheckoutSuccessAsync(
        string sessionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Handling checkout success for session {SessionId}", sessionId);

            // 1. Retrieve Stripe session
            var service = new SessionService();
            var session = await service.GetAsync(sessionId, cancellationToken: cancellationToken);

            if (session == null)
            {
                _logger.LogWarning("Stripe session not found: {SessionId}", sessionId);
                return (false, "Payment session not found", null, null);
            }

            // 2. Verify payment status
            if (session.PaymentStatus != "paid")
            {
                _logger.LogWarning("Payment not completed for session {SessionId}, status: {Status}", sessionId, session.PaymentStatus);
                return (false, "Payment not completed", null, null);
            }

            // 3. Get payment log
            var paymentLog = await _unitOfWork.PaymentLogRepository.GetBySessionIdAsync(sessionId, cancellationToken);
            if (paymentLog == null)
            {
                _logger.LogError("Payment log not found for session {SessionId}", sessionId);
                return (false, "Payment record not found", null, null);
            }

            // Check if already processed
            if (paymentLog.Status == "Success")
            {
                _logger.LogInformation("Payment already processed for session {SessionId}", sessionId);
                var existingSubscription = await _unitOfWork.UserSubscriptionRepository
                    .GetActiveSubscriptionAsync(userId, cancellationToken);
                return (true, "Payment already processed", existingSubscription?.Id, paymentLog.TransactionId);
            }

            // 4. Begin transaction
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // 5. Get user and plan
                var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);
                var plan = await _unitOfWork.SubscriptionPlanRepository.GetByIdAsync(paymentLog.SubscriptionPlanId!.Value, cancellationToken);

                if (user == null || plan == null)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return (false, "User or plan not found", null, null);
                }

                // 6. Create Payment record
                var payment = new Domain.Entities.Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    PaymentTypeId = (await _unitOfWork.PaymentTypeRepository.GetByNameAsync("Card", cancellationToken))!.Id,
                    SubscriptionPlanId = plan.Id,
                    OfferId = paymentLog.OfferId,
                    TotalPrice = paymentLog.FinalAmount,
                    Currency = paymentLog.Currency,
                    Status = "Completed",
                    TransactionId = session.PaymentIntentId,
                    PaymentMethod = "Card",
                    PaymentGateway = "Stripe",
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow
                };

                await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);

                // 7. Update payment log
                paymentLog.PaymentId = payment.Id;
                paymentLog.TransactionId = session.PaymentIntentId;
                paymentLog.MarkAsSuccess(session.PaymentIntentId);
                await _unitOfWork.PaymentLogRepository.UpdateAsync(paymentLog, cancellationToken);

                // 8. Update offer usage if applicable
                if (paymentLog.OfferId.HasValue)
                {
                    var offer = await _unitOfWork.OfferRepository.GetByIdAsync(paymentLog.OfferId.Value, cancellationToken);
                    if (offer != null)
                    {
                        offer.IncrementUsage();
                        await _unitOfWork.OfferRepository.UpdateAsync(offer, cancellationToken);
                    }
                }

                // 9. Cancel existing subscription if any
                var existingSubscription = await _unitOfWork.UserSubscriptionRepository
                    .GetActiveSubscriptionAsync(userId, cancellationToken);

                if (existingSubscription != null)
                {
                    existingSubscription.IsActive = false;
                    existingSubscription.Status = "Cancelled";
                    existingSubscription.CancelledAt = DateTime.UtcNow;
                    await _unitOfWork.UserSubscriptionRepository.UpdateAsync(existingSubscription, cancellationToken);
                }

                // 10. Create new subscription
                var subscription = new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    SubscriptionPlanId = plan.Id,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddMonths(1),
                    IsActive = true,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.UserSubscriptionRepository.AddAsync(subscription, cancellationToken);

                // 11. Update user
                user.CurrentSubscriptionPlanId = plan.Id;
                user.MarkPaymentCompleted();
                user.HasCompletedOnboarding = true;
                user.Activate(); // Activate user account
                await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);

                // 12. Create default profile if user doesn't have one
                var userProfiles = await _unitOfWork.ProfileRepository.GetUserProfilesAsync(userId, cancellationToken);
                if (!userProfiles.Any())
                {
                    var adultProfileType = await _unitOfWork.ProfileTypeRepository.GetByNameAsync("Adult", cancellationToken);
                    if (adultProfileType != null)
                    {
                        var defaultProfile = new Profile(
                            userId: userId,
                            name: user.Email.Split('@')[0], // Use email prefix as profile name
                            profileTypeId: adultProfileType.Id,
                            avatarUrl: "/avatars/default-adult.png"
                        );

                        await _unitOfWork.ProfileRepository.AddAsync(defaultProfile, cancellationToken);
                        _logger.LogInformation("Created default profile for user {UserId}", userId);
                    }
                }

                // 13. Update registration progress
                var progress = await _unitOfWork.UserRegistrationProgressRepository.GetByUserIdAsync(userId, cancellationToken);
                if (progress != null)
                {
                    progress.MarkPaymentCompleted(session.PaymentIntentId ?? session.Id);
                    await _unitOfWork.UserRegistrationProgressRepository.UpdateAsync(progress, cancellationToken);
                }

                // 14. Commit transaction
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("Successfully processed payment for user {UserId}, subscription {SubscriptionId}", 
                    userId, subscription.Id);

                return (true, "Payment successful. Your subscription is now active!", subscription.Id, session.PaymentIntentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing checkout success, rolling back transaction");
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling checkout success for session {SessionId}", sessionId);
            return (false, "An error occurred processing your payment", null, null);
        }
    }

    public async Task<bool> VerifyWebhookSignatureAsync(string payload, string signature)
    {
        try
        {
            var stripeEvent = await Task.Run(() => EventUtility.ConstructEvent(
                payload,
                signature,
                _stripeSettings.WebhookSecret
            ));

            return stripeEvent != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Invalid webhook signature");
            return false;
        }
    }
}
