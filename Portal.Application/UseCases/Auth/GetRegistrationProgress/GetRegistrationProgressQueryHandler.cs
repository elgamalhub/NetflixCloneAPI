//using MediatR;
//using Microsoft.Extensions.Logging;
//using Portal.Domain.Enums;
//using Portal.Domain.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Application.UseCases.Auth.GetRegistrationProgress;

//public class GetRegistrationProgressQueryHandler
//    : IRequestHandler<GetRegistrationProgressQuery, ApiResponse<RegistrationProgressDto>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly ILogger<GetRegistrationProgressQueryHandler> _logger;

//    public GetRegistrationProgressQueryHandler(
//        IUnitOfWork unitOfWork,
//        ILogger<GetRegistrationProgressQueryHandler> logger)
//    {
//        _unitOfWork = unitOfWork;
//        _logger = logger;
//    }

//    public async Task<ApiResponse<RegistrationProgressDto>> Handle(
//        GetRegistrationProgressQuery request,
//        CancellationToken cancellationToken)
//    {
//        try
//        {
//            // Get user's registration progress
//            var progress = await _unitOfWork.UserRegistrationProgressRepository
//                .GetByUserIdAsync(request.UserId, cancellationToken);

//            if (progress == null)
//            {
//                _logger.LogWarning("No registration progress found for user: {UserId}", request.UserId);
//                return ApiResponse<RegistrationProgressDto>.Failure(
//                    "NOT_FOUND",
//                    "Registration progress not found.");
//            }

//            // Calculate progress percentage
//            int progressPercentage = progress.CurrentStep switch
//            {
//                RegistrationStep.EmailVerificationPending => 20,
//                RegistrationStep.PasswordSetupPending => 40,
//                RegistrationStep.PlanSelectionPending => 60,
//                RegistrationStep.PaymentPending => 80,
//                RegistrationStep.Completed => 100,
//                _ => 0
//            };

//            // Show "Finish Up" button if user started but didn't complete
//            bool showFinishUpButton = progress.EmailVerified && !progress.RegistrationCompleted;

//            // Get chosen plan name if selected
//            string? chosenPlanName = null;
//            if (progress.ChosenPlanId.HasValue)
//            {
//                var plan = await _unitOfWork.SubscriptionPlanRepository
//                    .GetByIdAsync(progress.ChosenPlanId.Value, cancellationToken);
//                chosenPlanName = plan?.DisplayName;
//            }

//            var dto = new RegistrationProgressDto
//            {
//                CurrentStep = progress.CurrentStep,
//                CurrentStepName = progress.CurrentStep.ToString(),
//                CurrentStepDescription = progress.GetCurrentStepDescription(),
//                NextStepUrl = progress.GetNextStepUrl(),

//                EmailVerified = progress.EmailVerified,
//                PasswordSet = progress.PasswordSet,
//                PlanChosen = progress.PlanChosen,
//                PaymentCompleted = progress.PaymentCompleted,
//                RegistrationCompleted = progress.RegistrationCompleted,

//                EmailVerifiedAt = progress.EmailVerifiedAt,
//                PasswordSetAt = progress.PasswordSetAt,
//                PlanChosenAt = progress.PlanChosenAt,
//                PaymentCompletedAt = progress.PaymentCompletedAt,

//                ProgressPercentage = progressPercentage,
//                ShowFinishUpButton = showFinishUpButton,

//                ChosenPlanId = progress.ChosenPlanId,
//                ChosenPlanName = chosenPlanName
//            };

//            _logger.LogInformation(
//                "Retrieved registration progress for user {UserId}: Step {Step}",
//                request.UserId,
//                progress.CurrentStep);

//            return ApiResponse<RegistrationProgressDto>.Success(dto);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error getting registration progress for user {UserId}", request.UserId);
//            return ApiResponse<RegistrationProgressDto>.Failure(
//                "SERVER_ERROR",
//                "An error occurred while retrieving progress.");
//        }
//    }
//}