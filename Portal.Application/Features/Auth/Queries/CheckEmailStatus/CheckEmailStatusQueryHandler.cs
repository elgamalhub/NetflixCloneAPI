using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Queries.CheckEmailStatus
{
    public class CheckEmailStatusQueryHandler
        : IRequestHandler<CheckEmailStatusQuery, ApiResponse<EmailStatusResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CheckEmailStatusQueryHandler> _logger;
        private readonly IJwtService _jwtService;

        public CheckEmailStatusQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<CheckEmailStatusQueryHandler> logger,
            IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _jwtService = jwtService;
        }

        public async Task<ApiResponse<EmailStatusResponseDto>> Handle(
            CheckEmailStatusQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return ApiResponse<EmailStatusResponseDto>.Failure(
                        "INVALID_EMAIL",
                        "Email is required.");
                }

                var email = request.Email.Trim().ToLowerInvariant();

                // Check if user exists
                var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);

                // SCENARIO 1: New user (doesn't exist)
                if (user == null)
                {
                    _logger.LogInformation("Email check for new user: {Email}", email);
                    
                    return ApiResponse<EmailStatusResponseDto>.Success(
                        new EmailStatusResponseDto
                        {
                            UserExists = false,
                            CurrentStep = "new_user",
                            Message = "Welcome! Let's get you started.",
                            NextAction = "register",
                            IsEmailVerified = false,
                            HasPassword = false,
                            HasChosenPlan = false,
                            HasCompletedPayment = false
                        });
                }

                // User exists - determine their current step
                var hasPassword = !string.IsNullOrEmpty(user.PasswordHash);
                var hasChosenPlan = user.CurrentSubscriptionPlanId.HasValue;
                var hasCompletedPayment = user.HasCompletedPayment;
                var isPasswordlessUser = user.IsEmailVerified && !hasPassword; // NEW: Email verified but no password

                string currentStep;
                string message;
                string nextAction;
                string? token = null;
                string? refreshToken = null;
                DateTime? tokenExpiresAt = null;
                string? activationToken = null; // NEW: For password-less users

                // SCENARIO 2: Email not verified yet
                if (!user.IsEmailVerified)
                {
                    currentStep = "verify_email";
                    message = "Please verify your email. Check your inbox for the activation link.";
                    nextAction = "verify_email";
                    
                    // Generate new activation token for unverified user
                    activationToken = _jwtService.GenerateActivationToken(user.Email);
                    
                    // Save activation token to database
                    var newActivationToken = new UserToken
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Token = activationToken,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddHours(24),
                        IsUsed = false
                    };
                    await _unitOfWork.ActivationTokenRepository.AddAsync(newActivationToken, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                // SCENARIO 3: Email verified but no password (PASSWORD-LESS USER)
                else if (isPasswordlessUser && !hasChosenPlan)
                {
                    currentStep = "choose_plan";
                    message = "Please choose your subscription plan to continue.";
                    nextAction = "choose_plan_with_token";
                    
                    // Generate activation token for password-less user to resume
                    activationToken = _jwtService.GenerateActivationToken(user.Email);
                    
                    // Save activation token to database
                    var newActivationToken = new UserToken
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Token = activationToken,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddHours(24),
                        IsUsed = false
                    };
                    await _unitOfWork.ActivationTokenRepository.AddAsync(newActivationToken, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    
                    _logger.LogInformation("Generated activation token for password-less user {Email} to resume registration", email);
                }
                // SCENARIO 4: Email verified, no password, plan chosen but payment not completed
                else if (isPasswordlessUser && hasChosenPlan && !hasCompletedPayment)
                {
                    currentStep = "payment";
                    message = "Please complete your payment to activate your subscription.";
                    nextAction = "payment";

                    // Generate access token for payment
                    var userRole = user.Role?.Name ?? "Subscriber";
                    token = _jwtService.GenerateAccessToken(user.Id, user.Email, userRole);
                    refreshToken = _jwtService.GenerateRefreshToken();
                    tokenExpiresAt = DateTime.UtcNow.AddHours(1);

                    // Save refresh token
                    var newRefreshToken = new Portal.Domain.Entities.RefreshToken(user.Id, refreshToken, expiryDays: 7);
                    await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Generated token for password-less user {Email} at payment step", email);
                }
                // SCENARIO 5: Password-based user without password set
                else if (!hasPassword && !isPasswordlessUser)
                {
                    currentStep = "set_password";
                    message = "Please set your password to continue.";
                    nextAction = "set_password";
                }
                // SCENARIO 6: Password set but no plan chosen - GENERATE TOKEN
                else if (hasPassword && !hasChosenPlan)
                {
                    currentStep = "choose_plan";
                    message = "Please choose your subscription plan.";
                    nextAction = "choose_plan";

                    // Generate JWT token for user to continue registration
                    var userRole = user.Role?.Name ?? "Subscriber";
                    token = _jwtService.GenerateAccessToken(user.Id, user.Email, userRole);
                    refreshToken = _jwtService.GenerateRefreshToken();
                    tokenExpiresAt = DateTime.UtcNow.AddHours(1);

                    // Save refresh token
                    var newRefreshToken = new Portal.Domain.Entities.RefreshToken(user.Id, refreshToken, expiryDays: 7);
                    await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Generated token for user {Email} at choose_plan step", email);
                }
                // SCENARIO 7: Plan chosen but payment not completed - GENERATE TOKEN
                else if (!hasCompletedPayment)
                {
                    currentStep = "payment";
                    message = "Please complete your payment to activate your subscription.";
                    nextAction = "payment";

                    // Generate JWT token for user to complete payment
                    var userRole = user.Role?.Name ?? "Subscriber";
                    token = _jwtService.GenerateAccessToken(user.Id, user.Email, userRole);
                    refreshToken = _jwtService.GenerateRefreshToken();
                    tokenExpiresAt = DateTime.UtcNow.AddHours(1);

                    // Save refresh token
                    var newRefreshToken = new Portal.Domain.Entities.RefreshToken(user.Id, refreshToken, expiryDays: 7);
                    await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Generated token for user {Email} at payment step", email);
                }
                // SCENARIO 8: Everything completed
                else
                {
                    currentStep = "completed";
                    message = "Your account is active. Please login.";
                    nextAction = "login";
                }

                // Get current plan name if exists
                string? currentPlanName = null;
                Guid? subscriptionPlanId = null;
                if (hasChosenPlan && user.CurrentSubscriptionPlanId.HasValue)
                {
                    var plan = await _unitOfWork.SubscriptionPlanRepository
                        .GetByIdAsync(user.CurrentSubscriptionPlanId.Value, cancellationToken);
                    currentPlanName = plan?.DisplayName;
                    subscriptionPlanId = user.CurrentSubscriptionPlanId.Value;
                }

                _logger.LogInformation(
                    "Email check for existing user: {Email}, Step: {Step}",
                    email,
                    currentStep);

                return ApiResponse<EmailStatusResponseDto>.Success(
                    new EmailStatusResponseDto
                    {
                        UserExists = true,
                        CurrentStep = currentStep,
                        Message = message,
                        NextAction = nextAction,
                        IsEmailVerified = user.IsEmailVerified,
                        HasPassword = hasPassword,
                        HasChosenPlan = hasChosenPlan,
                        HasCompletedPayment = hasCompletedPayment,
                        CurrentPlanName = currentPlanName,
                        SubscriptionPlanId = subscriptionPlanId,
                        Token = token,
                        RefreshToken = refreshToken,
                        TokenExpiresAt = tokenExpiresAt,
                        IsPasswordlessUser = isPasswordlessUser,
                        ActivationToken = activationToken
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking email status for {Email}", request.Email);
                return ApiResponse<EmailStatusResponseDto>.Failure(
                    "SERVER_ERROR",
                    "An error occurred while checking email status.");
            }
        }
    }
}
