using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ApiResponse<ResetPasswordResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly ILogger<ResetPasswordCommandHandler> _logger;

    public ResetPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        ILogger<ResetPasswordCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResponse<ResetPasswordResponseDto>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.Token))
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");

            if (string.IsNullOrWhiteSpace(request.NewPassword))
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_PASSWORD",
                    "Password is required.");

            if (request.NewPassword != request.ConfirmPassword)
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "PASSWORD_MISMATCH",
                    "Passwords do not match.");

            if (request.NewPassword.Length < 8)
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "WEAK_PASSWORD",
                    "Password must be at least 8 characters long.");

            var email = request.Email.Trim().ToLowerInvariant();

            // Validate JWT token
            var tokenValidation = _jwtService.ValidateResetPasswordToken(request.Token);
            if (!tokenValidation.IsValid)
            {
                _logger.LogWarning("Invalid reset password token for email: {Email}", email);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Verify email matches token
            if (!string.Equals(tokenValidation.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Email mismatch in reset password. Token email: {TokenEmail}, Provided email: {Email}",
                    tokenValidation.Email, email);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid reset token.");
            }

            // Get valid token from database
            var resetToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(request.Token, cancellationToken);

            if (resetToken == null)
            {
                _logger.LogWarning("Reset token not found or invalid in database for email: {Email}", email);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(resetToken.UserId.Value, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User not found for reset token: {TokenId}", resetToken.Id);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Verify user email matches
            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("User email mismatch in reset password");
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid reset token.");
            }

            // Hash password and update user
            var passwordHash = _passwordHasher.HashPassword(request.NewPassword);
            user.UpdatePasswordHash(passwordHash);

            // Mark token as used
            resetToken.MarkAsUsed();

            // Save changes
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.ActivationTokenRepository.UpdateAsync(resetToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Password reset successfully for user: {Email}", email);

            return ApiResponse<ResetPasswordResponseDto>.Success(
                new ResetPasswordResponseDto
                {
                    Message = "Password reset successfully. You can now login with your new password."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for email {Email}", request.Email);
            return ApiResponse<ResetPasswordResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while resetting the password.");
        }
    }
}
