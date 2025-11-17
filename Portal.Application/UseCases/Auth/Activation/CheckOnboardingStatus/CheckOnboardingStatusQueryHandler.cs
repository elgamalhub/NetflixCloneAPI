using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Auth.Activation.CheckOnboardingStatus;

public class CheckOnboardingStatusQueryHandler
    : IRequestHandler<CheckOnboardingStatusQuery, ApiResponse<OnboardingStatusDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CheckOnboardingStatusQueryHandler> _logger;

    public CheckOnboardingStatusQueryHandler(
        IUnitOfWork unitOfWork,
        ILogger<CheckOnboardingStatusQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<OnboardingStatusDto>> Handle(
        CheckOnboardingStatusQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get user with subscription info
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", request.UserId);
                return ApiResponse<OnboardingStatusDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            var hasPassword = !string.IsNullOrEmpty(user.PasswordHash);
            var hasChosenPlan = user.CurrentSubscriptionPlanId.HasValue;

            string nextStep;
            if (!user.IsEmailVerified)
                nextStep = "verify_email";
            else if (!hasPassword)
                nextStep = "set_password";
            else if (!hasChosenPlan)
                nextStep = "choose_plan";
            else
                nextStep = "completed";

            string? currentPlanName = null;
            if (hasChosenPlan && user.CurrentSubscriptionPlanId.HasValue)
            {
                var plan = await _unitOfWork.SubscriptionPlanRepository
                    .GetByIdAsync(user.CurrentSubscriptionPlanId.Value, cancellationToken);
                currentPlanName = plan?.DisplayName;
            }

            var status = new OnboardingStatusDto
            {
                IsEmailVerified = user.IsEmailVerified,
                HasPassword = hasPassword,
                HasChosenPlan = hasChosenPlan,
                HasCompletedOnboarding = user.HasCompletedOnboarding,
                NextStep = nextStep,
                CurrentPlanName = currentPlanName
            };

            _logger.LogInformation(
                "Onboarding status for user {UserId}: {NextStep}",
                request.UserId,
                nextStep);

            return ApiResponse<OnboardingStatusDto>.Success(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking onboarding status for user {UserId}", request.UserId);
            return ApiResponse<OnboardingStatusDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while checking status.");
        }
    }
}