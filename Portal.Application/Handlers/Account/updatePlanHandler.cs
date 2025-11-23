using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.Commands.Account.UpdatePlan;
using Portal.Application.DTOs.Account;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Account
{
    public class updatePlanCommandHandler
    : IRequestHandler<UpdatePlanCommand, ApiResponse<UpdatePlanResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ChoosePlanCommandHandler> _logger;

        public updatePlanCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<ChoosePlanCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<UpdatePlanResponseDto>> Handle(
            UpdatePlanCommand request,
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
                    return ApiResponse<UpdatePlanResponseDto>.Failure(
                        "USER_NOT_FOUND",
                        "User not found.");
                }

                _logger.LogInformation("User found: {Email}, HasPassword: {HasPassword}, IsVerified: {IsVerified}, HasCompleted: {HasCompleted}",
                  user.Email, !string.IsNullOrEmpty(user.PasswordHash), user.IsEmailVerified, user.HasCompletedOnboarding);

                

               

                // Get subscription plan
                var plan = await _unitOfWork.SubscriptionPlanRepository
               .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

                if (plan == null || !plan.IsActive)
                {
                    _logger.LogWarning("Invalid subscription plan selected: {PlanId}", request.SubscriptionPlanId);
                    return ApiResponse<UpdatePlanResponseDto>.Failure(
                        "INVALID_PLAN",
                        "Selected subscription plan is not available.");
                }

                _logger.LogInformation("Plan found: {PlanName}, Price: {Price}", plan.Name, plan.MonthlyPrice);


                user.CurrentSubscriptionPlanId = plan.Id;

                await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);

                _logger.LogInformation("Saving changes to database...");
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
           "User {Email} chose plan {PlanName}, awaiting payment",
                      user.Email,
                 plan.Name);

                return ApiResponse<UpdatePlanResponseDto>.Success(
                 new UpdatePlanResponseDto
                 {
                     Message = $"Plan has been updated.",
                     PlanName = plan.DisplayName,
                 });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error choosing subscription plan. Message: {Message}, StackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return ApiResponse<UpdatePlanResponseDto>.Failure(
                    "SERVER_ERROR",
                    $"An error occurred while processing your request: {ex.Message}");
            }
        }
    }
}
