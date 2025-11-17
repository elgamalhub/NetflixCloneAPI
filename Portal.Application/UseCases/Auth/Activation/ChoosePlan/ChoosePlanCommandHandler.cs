
using global::Portal.Domain.Entities;
using global::Portal.Domain.Interfaces;
using global::Portal.Shared.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Events;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlan;

public class ChoosePlanCommandHandler
    : IRequestHandler<ChoosePlanCommand, ApiResponse<ChoosePlanResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly ILogger<ChoosePlanCommandHandler> _logger;

    public ChoosePlanCommandHandler(
        IUnitOfWork unitOfWork,
        IMediator mediator,
        ILogger<ChoosePlanCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<ApiResponse<ChoosePlanResponseDto>> Handle(
        ChoosePlanCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get valid activation token
            var activationToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(request.Token, cancellationToken);

            if (activationToken == null)
            {
                _logger.LogWarning("Invalid or expired token for plan selection");
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(activationToken.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User not found for token: {TokenId}", activationToken.Id);
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Check if user has already completed onboarding
            if (user.HasCompletedOnboarding)
            {
                _logger.LogWarning("User already completed onboarding: {Email}", user.Email);
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "ALREADY_COMPLETED",
                    "Account setup already completed.");
            }

            // Verify user has set password
            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                _logger.LogWarning("User trying to choose plan without setting password: {Email}", user.Email);
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "PASSWORD_REQUIRED",
                    "Please set your password first.");
            }

            // Get subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
                .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

            if (plan == null || !plan.IsActive)
            {
                _logger.LogWarning("Invalid subscription plan selected: {PlanId}", request.SubscriptionPlanId);
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "INVALID_PLAN",
                    "Selected subscription plan is not available.");
            }

            // Create user subscription
            var subscription = new UserSubscription
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                SubscriptionPlanId = plan.Id,
                StartDate = DateTime.UtcNow,
                IsActive = true,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.UserSubscriptionRepository.AddAsync(subscription, cancellationToken);

            // Update user
            user.CurrentSubscriptionPlanId = plan.Id;
            user.HasCompletedOnboarding = true;
            user.Activate(); // Ensure user is activated

            // Mark activation token as used
            activationToken.IsUsed = true;
            activationToken.UsedAt = DateTime.UtcNow;

            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.ActivationTokenRepository.UpdateAsync(activationToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {Email} completed onboarding with plan {PlanName}",
                user.Email,
                plan.Name);

            // Publish event for welcome email or analytics
            await _mediator.Publish(
                new UserOnboardingCompletedEvent(user.Id, user.Email, plan.Name),
                cancellationToken);

            return ApiResponse<ChoosePlanResponseDto>.Success(
                new ChoosePlanResponseDto
                {
                    Message = "Account setup completed successfully!",
                    PlanName = plan.DisplayName,
                    AccountActivated = true
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error choosing subscription plan");
            return ApiResponse<ChoosePlanResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }
}

