using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.VerifyResetToken;

public class VerifyResetTokenCommandHandler : IRequestHandler<VerifyResetTokenCommand, ApiResponse<VerifyResetTokenResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<VerifyResetTokenCommandHandler> _logger;

    public VerifyResetTokenCommandHandler(
        IUnitOfWork _unitOfWork,
        IJwtService jwtService,
        ILogger<VerifyResetTokenCommandHandler> logger)
    {
        this._unitOfWork = _unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResponse<VerifyResetTokenResponseDto>> Handle(
        VerifyResetTokenCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Token))
            {
                _logger.LogWarning("Verify reset token attempt with empty token");
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");
            }

            // Validate JWT token structure and signature
            var tokenValidation = _jwtService.ValidateResetPasswordToken(request.Token);
            if (!tokenValidation.IsValid)
            {
                _logger.LogWarning("Invalid reset password JWT token: {Error}", tokenValidation.ErrorMessage);
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Get valid token from database
            var resetToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(request.Token, cancellationToken);

            if (resetToken == null)
            {
                _logger.LogWarning("Reset token not found or invalid in database");
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(resetToken.UserId.Value, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User not found for reset token: {TokenId}", resetToken.Id);
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            _logger.LogInformation("Reset password token verified successfully for user: {Email}", user.Email);

            return ApiResponse<VerifyResetTokenResponseDto>.Success(
                new VerifyResetTokenResponseDto
                {
                    Message = "Token is valid. You can now reset your password.",
                    Email = user.Email,
                    IsValid = true
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying reset password token");
            return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while verifying the token.");
        }
    }
}
