using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlanWithActivationToken;

public class ChoosePlanWithActivationTokenCommandHandler
    : IRequestHandler<ChoosePlanWithActivationTokenCommand, ApiResponse<ChoosePlanWithActivationTokenResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<ChoosePlanWithActivationTokenCommandHandler> _logger;

    public ChoosePlanWithActivationTokenCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        ILogger<ChoosePlanWithActivationTokenCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResponse<ChoosePlanWithActivationTokenResponseDto>> Handle(
        ChoosePlanWithActivationTokenCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Validate activation token
            var tokenValidation = _jwtService.ValidateActivationToken(request.ActivationToken);
            if (!tokenValidation.IsValid)
            {
                _logger.LogWarning("Invalid activation token: {Error}", tokenValidation.ErrorMessage);
                return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            // 2. Get activation token from database
            var activationToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(request.ActivationToken, cancellationToken);

            if (activationToken == null)
            {
                _logger.LogWarning("Activation token not found in database");
                return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            // 3. Get or create user
            User user;
            
            if (activationToken.UserId.HasValue)
            {
                // User already created (token was used before)
                user = await _unitOfWork.UserRepository
                    .GetByIdAsync(activationToken.UserId.Value, cancellationToken);
                
                if (user == null)
                {
                    return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                        "USER_NOT_FOUND",
                        "User not found.");
                }
            }
            else
            {
                // First time using activation token - create user
                var defaultRole = await _unitOfWork.RoleRepository.GetByNameAsync("Subscriber", cancellationToken);
                if (defaultRole == null)
                {
                    throw new Exception("Default role 'Subscriber' not found in DB.");
                }

                user = new User(activationToken.Email, defaultRole.Id);
                user.VerifyEmail(); // Mark email as verified
                
                await _unitOfWork.UserRepository.AddAsync(user);
                
                activationToken.UserId = user.Id;
                activationToken.MarkAsUsed();
                
                await _unitOfWork.ActivationTokenRepository.UpdateAsync(activationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                
                _logger.LogInformation("Created new user from activation token: {Email}", user.Email);
            }

            // 4. Check if user has already completed onboarding
            if (user.HasCompletedOnboarding)
            {
                _logger.LogWarning("User already completed onboarding: {Email}", user.Email);
                return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                    "ALREADY_COMPLETED",
                    "Account setup already completed. Please login.");
            }

            // 5. Get subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
                .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

            if (plan == null || !plan.IsActive)
            {
                _logger.LogWarning("Invalid subscription plan selected: {PlanId}", request.SubscriptionPlanId);
                return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                    "INVALID_PLAN",
                    "Selected subscription plan is not available.");
            }

            // 6. Save chosen plan
            user.CurrentSubscriptionPlanId = plan.Id;
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {Email} chose plan {PlanName}, awaiting payment",
                user.Email,
                plan.Name);

            // 7. Generate proper access token for payment step
            var userRole = user.Role?.Name ?? "Subscriber";
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, userRole);
            var refreshTokenString = _jwtService.GenerateRefreshToken();
            
            // Save refresh token
            var refreshToken = new RefreshToken(user.Id, refreshTokenString, expiryDays: 7);
            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Success(
                new ChoosePlanWithActivationTokenResponseDto
                {
                    Message = $"Plan selected! Please complete payment of {plan.MonthlyPrice} {plan.Currency} to activate your subscription.",
                    PlanName = plan.DisplayName,
                    AccountActivated = false,
                    RequiresPayment = true,
                    Amount = plan.MonthlyPrice,
                    Currency = plan.Currency,
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenString,
                    TokenExpiresAt = DateTime.UtcNow.AddHours(1)
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error choosing plan with activation token");
            return ApiResponse<ChoosePlanWithActivationTokenResponseDto>.Failure(
                "SERVER_ERROR",
                $"An error occurred while processing your request: {ex.Message}");
        }
    }
}
