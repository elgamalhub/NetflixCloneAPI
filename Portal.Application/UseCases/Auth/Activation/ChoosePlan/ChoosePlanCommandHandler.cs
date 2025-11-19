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
            _logger.LogInformation("Processing choose plan request for UserId: {UserId}, PlanId: {PlanId}", 
                request.UserId, 
                request.SubscriptionPlanId);

            // Get user directly from UserId (populated from JWT claims)
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User not found: {UserId}", request.UserId);
                return ApiResponse<ChoosePlanResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            _logger.LogInformation("User found: {Email}, HasPassword: {HasPassword}, IsVerified: {IsVerified}, HasCompleted: {HasCompleted}",
              user.Email, !string.IsNullOrEmpty(user.PasswordHash), user.IsEmailVerified, user.HasCompletedOnboarding);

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

            _logger.LogInformation("Plan found: {PlanName}, Price: {Price}", plan.Name, plan.MonthlyPrice);

             // DO NOT create subscription yet - wait for payment
            // Just save the chosen plan for the user
            
                // Update user with chosen plan (but don't activate subscription yet)
                user.CurrentSubscriptionPlanId = plan.Id;
                // DO NOT set HasCompletedOnboarding = true here! User must complete payment first

           await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);

                _logger.LogInformation("Saving changes to database...");
             await _unitOfWork.SaveChangesAsync(cancellationToken);

          _logger.LogInformation(
     "User {Email} chose plan {PlanName}, awaiting payment",
                user.Email,
           plan.Name);

    return ApiResponse<ChoosePlanResponseDto>.Success(
     new ChoosePlanResponseDto
                {
           Message = $"Plan selected! Please complete payment of {plan.MonthlyPrice} {plan.Currency} to activate your subscription.",
    PlanName = plan.DisplayName,
      AccountActivated = false, // Not activated until payment is complete
       RequiresPayment = true, // NEW: Indicate payment is required
     Amount = plan.MonthlyPrice,
   Currency = plan.Currency
   });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error choosing subscription plan. Message: {Message}, StackTrace: {StackTrace}", 
                ex.Message, ex.StackTrace);
            return ApiResponse<ChoosePlanResponseDto>.Failure(
                "SERVER_ERROR",
                $"An error occurred while processing your request: {ex.Message}");
        }
    }
}

