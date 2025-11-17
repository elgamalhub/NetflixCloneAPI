using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Domain.Entities;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.RequestRefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<RefreshTokenResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly ILogger<RefreshTokenCommandHandler> _logger;

        public RefreshTokenCommandHandler(
            IUnitOfWork unitOfWork,
            IJwtService jwtService,
            ILogger<RefreshTokenCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task<ApiResponse<RefreshTokenResponseDto>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    _logger.LogWarning("Refresh token request with empty token");
                    return ApiResponse<RefreshTokenResponseDto>.Failure(
                        "INVALID_TOKEN",
                        "Refresh token is required.");
                }

                // Get active refresh token from database (with User and Roles loaded)
                var token = await _unitOfWork.RefreshTokenRepository
                    .GetActiveTokenAsync(request.RefreshToken, cancellationToken);

                if (token == null)
                {
                    _logger.LogWarning("Refresh token not found or expired: {Token}",
                        request.RefreshToken.Substring(0, Math.Min(10, request.RefreshToken.Length)));
                    return ApiResponse<RefreshTokenResponseDto>.Failure(
                        "INVALID_TOKEN",
                        "Invalid or expired refresh token.");
                }

                var user = token.User;

                // Additional validation: Check if user exists
                if (user == null)
                {
                    _logger.LogError("User not found for refresh token: {TokenId}", token.Id);
                    return ApiResponse<RefreshTokenResponseDto>.Failure(
                        "USER_NOT_FOUND",
                        "User not found.");
                }

                // Check if user account is still active
                if (!user.IsActive)
                {
                    _logger.LogWarning("Refresh token used for deactivated user: {UserId}, {Email}",
                        user.Id, user.Email);
                    return ApiResponse<RefreshTokenResponseDto>.Failure(
                        "ACCOUNT_DEACTIVATED",
                        "Your account has been deactivated.");
                }

                // Check if email is still verified (security check)
                if (!user.IsEmailVerified)
                {
                    _logger.LogWarning("Refresh token used for unverified user: {UserId}, {Email}",
                        user.Id, user.Email);
                    return ApiResponse<RefreshTokenResponseDto>.Failure(
                        "EMAIL_NOT_VERIFIED",
                        "Email verification required.");
                }

                // Get user roles for new access token
                var userRoles = user.UserRoles?.Select(ur => ur.Role.Name).ToList()
                    ?? new List<string>();

                // Generate new access token
                var newAccessToken = _jwtService.GenerateAccessToken(
                    user.Id,
                    user.Email,
                    userRoles);

                // Generate new refresh token
                var newRefreshTokenString = _jwtService.GenerateRefreshToken();

                // Create new refresh token entity
                var newRefreshToken = new RefreshToken(user.Id, newRefreshTokenString, expiryDays: 7)
                {
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent
                };

                // Revoke old token (sets IsRevoked, RevokedAt, ReplacedByToken)
                token.Revoke(newRefreshTokenString);

                // Save both operations in a single transaction
                await _unitOfWork.RefreshTokenRepository.UpdateAsync(token, cancellationToken);
                await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Refresh token rotated successfully for user: {UserId}, {Email}",
                    user.Id, user.Email);

                return ApiResponse<RefreshTokenResponseDto>.Success(
                    new RefreshTokenResponseDto
                    {
                        Token = newAccessToken,
                        RefreshToken = newRefreshTokenString,
                        ExpiresAt = DateTime.UtcNow.AddHours(1) // Access token expiry
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token for request: {RefreshToken}",
                    request.RefreshToken?.Substring(0, Math.Min(10, request.RefreshToken?.Length ?? 0)));
                return ApiResponse<RefreshTokenResponseDto>.Failure(
                    "SERVER_ERROR",
                    "An error occurred while refreshing token.");
            }
        }
    }
}
