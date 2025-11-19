using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.ProcessWalletPayment;

public class ProcessWalletPaymentCommandHandler
    : IRequestHandler<ProcessWalletPaymentCommand, ApiResponse<ProcessWalletPaymentResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProcessWalletPaymentCommandHandler> _logger;

    // Use the correct ProfileTypeId from SeedData
    private static readonly Guid AdultProfileTypeId = Guid.Parse("A1111111-1111-1111-1111-111111111111");

    public ProcessWalletPaymentCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<ProcessWalletPaymentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<ProcessWalletPaymentResponseDto>> Handle(
        ProcessWalletPaymentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting wallet payment process for user {UserId}, plan {PlanId}", 
                request.UserId, request.SubscriptionPlanId);

            // 1. Validate user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", request.UserId);
                return ApiResponse<ProcessWalletPaymentResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // 2. Validate subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
                .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

            if (plan == null || !plan.IsActive)
            {
                _logger.LogWarning("Invalid or inactive plan: {PlanId}", request.SubscriptionPlanId);
                return ApiResponse<ProcessWalletPaymentResponseDto>.Failure(
                    "INVALID_PLAN",
                    "Selected subscription plan is not available.");
            }

            // 3. Get Wallet payment type
            var walletPaymentType = (await _unitOfWork.PaymentTypeRepository
                .FindAsync(pt => pt.Name == "Wallet" && pt.IsActive, cancellationToken))
                .FirstOrDefault();

            if (walletPaymentType == null)
            {
                _logger.LogError("Wallet payment type not found or not active");
                return ApiResponse<ProcessWalletPaymentResponseDto>.Failure(
                    "WALLET_PAYMENT_NOT_AVAILABLE",
                    "Wallet payment is not available.");
            }

            // 4. Calculate total price
            decimal totalPrice = plan.MonthlyPrice;
            decimal discountAmount = 0;
            Guid? offerId = null;

            // 5. Apply offer/discount if provided
            if (!string.IsNullOrWhiteSpace(request.OfferCode))
            {
                try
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
                            _logger.LogInformation("Applied offer code {OfferCode} with discount {Discount}", 
                                request.OfferCode, discountAmount);
                        }
                        else
                        {
                            _logger.LogWarning("Offer code {OfferCode} not valid for plan {PlanId}", 
                                request.OfferCode, plan.Id);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Invalid or expired offer code: {OfferCode}", request.OfferCode);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error applying offer code {OfferCode}", request.OfferCode);
                    // Continue without discount
                }
            }

            decimal finalPrice = totalPrice - discountAmount;

            // Begin transaction for data consistency
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // 6. Create payment record
                var payment = new Domain.Entities.Payment
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    PaymentTypeId = walletPaymentType.Id,
                    SubscriptionPlanId = plan.Id,
                    OfferId = offerId,
                    TotalPrice = finalPrice,
                    Currency = plan.Currency,
                    Status = "Processing",
                    PaymentMethod = $"Wallet - {request.WalletProvider}",
                    PaymentGateway = request.WalletProvider,
                    CreatedAt = DateTime.UtcNow,
                    MetaData = $"Wallet payment via {request.WalletProvider} from {request.PhoneNumber}"
                };

                await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);
                _logger.LogInformation("Created payment record: {PaymentId}", payment.Id);

                // 7. Create wallet payment record
                var walletPayment = new WalletPayment
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    PhoneNumber = request.PhoneNumber,
                    WalletProvider = request.WalletProvider,
                    PaymentId = payment.Id,
                    Status = "Processing",
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.WalletPaymentRepository.AddAsync(walletPayment, cancellationToken);
                _logger.LogInformation("Created wallet payment record: {WalletPaymentId}", walletPayment.Id);

                // 8. Simulate wallet payment gateway integration
                var transactionRef = $"WALLET-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
                
                // Mark as completed - EF Core will track these changes automatically
                payment.MarkAsCompleted(transactionRef);
                walletPayment.MarkAsCompleted(transactionRef);
                
                // NO NEED to call UpdateAsync - entities are already tracked by EF Core!
                _logger.LogInformation("Marked payment as completed with transaction ref: {TransactionRef}", transactionRef);

                // 9. Activate subscription
                await ActivateUserSubscriptionAsync(user, plan, cancellationToken);
                _logger.LogInformation("Activated subscription for user {UserId}", user.Id);

                // 10. Create default profile
                var profileCreated = await CreateDefaultProfileAsync(user, cancellationToken);
                _logger.LogInformation("Profile creation result for user {UserId}: {ProfileCreated}", 
                    user.Id, profileCreated);

                // 11. Mark registration as completed
                user.MarkPaymentCompleted();
                user.HasCompletedOnboarding = true;
                
                // Update registration progress
                var registrationProgress = await _unitOfWork.UserRegistrationProgressRepository
                    .GetByUserIdAsync(user.Id, cancellationToken);
                
                if (registrationProgress != null)
                {
                    registrationProgress.MarkPaymentCompleted(transactionRef);
                    _logger.LogInformation("Updated registration progress for user {UserId}", user.Id);
                }
                else
                {
                    _logger.LogWarning("No registration progress found for user {UserId}", user.Id);
                }

                // User entity needs UpdateAsync because it was loaded from database
                await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
                
                // Save all changes in one go
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                
                // Commit transaction
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation(
                    "Wallet payment completed successfully for user {UserId}, subscription activated, profile created: {ProfileCreated}",
                    user.Id, profileCreated);

                return ApiResponse<ProcessWalletPaymentResponseDto>.Success(
                    new ProcessWalletPaymentResponseDto
                    {
                        PaymentId = payment.Id,
                        WalletPaymentId = walletPayment.Id,
                        Status = payment.Status,
                        Amount = finalPrice,
                        Currency = plan.Currency,
                        PhoneNumber = request.PhoneNumber,
                        WalletProvider = request.WalletProvider,
                        TransactionReference = transactionRef,
                        Message = "Wallet payment processed successfully! Your subscription is now active.",
                        SubscriptionActivated = true,
                        ProfileCreated = profileCreated
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during transaction for user {UserId}, rolling back", request.UserId);
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing wallet payment for user {UserId}. Exception details: {ExceptionType} - {Message}", 
                request.UserId, ex.GetType().Name, ex.Message);
            
            if (ex.InnerException != null)
            {
                _logger.LogError("Inner exception: {InnerExceptionType} - {InnerMessage}", 
                    ex.InnerException.GetType().Name, ex.InnerException.Message);
            }

            return ApiResponse<ProcessWalletPaymentResponseDto>.Failure(
                "SERVER_ERROR",
                $"An error occurred while processing wallet payment: {ex.Message}");
        }
    }

    private async Task ActivateUserSubscriptionAsync(
        User user,
        SubscriptionPlan plan,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Activating subscription for user {UserId} with plan {PlanId}", 
                user.Id, plan.Id);

            // Cancel existing subscription if any
            var existingSubscription = await _unitOfWork.UserSubscriptionRepository
                .GetActiveSubscriptionAsync(user.Id, cancellationToken);

            if (existingSubscription != null)
            {
                existingSubscription.IsActive = false;
                existingSubscription.Status = "Cancelled";
                existingSubscription.CancelledAt = DateTime.UtcNow;
                await _unitOfWork.UserSubscriptionRepository.UpdateAsync(existingSubscription, cancellationToken);
                _logger.LogInformation("Cancelled existing subscription {SubscriptionId} for user {UserId}", 
                    existingSubscription.Id, user.Id);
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
            _logger.LogInformation("Created new subscription {SubscriptionId} for user {UserId}", 
                subscription.Id, user.Id);

            // Update user's current plan
            user.CurrentSubscriptionPlanId = plan.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating subscription for user {UserId}", user.Id);
            throw;
        }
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
