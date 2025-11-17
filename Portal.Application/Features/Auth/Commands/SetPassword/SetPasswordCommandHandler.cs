using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.SetPassword
{
    public class SetPasswordCommandHandler
    : IRequestHandler<SetPasswordCommand, ApiResponse<SetPasswordResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<SetPasswordCommandHandler> _logger;

        public SetPasswordCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ILogger<SetPasswordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<ApiResponse<SetPasswordResponseDto>> Handle(
            SetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                // Get valid token from database
                var activationToken = await _unitOfWork.ActivationTokenRepository
                    .GetValidTokenAsync(request.Token, cancellationToken);

                if (activationToken == null)
                {
                    _logger.LogWarning("Invalid or expired token for password setup");
                    return ApiResponse<SetPasswordResponseDto>.Failure(
                        "INVALID_TOKEN",
                        "Invalid or expired activation token.");
                }

                // Get user
                var user = await _unitOfWork.UserRepository
                    .GetByIdAsync(activationToken.UserId, cancellationToken);

                if (user == null)
                {
                    _logger.LogError("User not found for token: {TokenId}", activationToken.Id);
                    return ApiResponse<SetPasswordResponseDto>.Failure(
                        "USER_NOT_FOUND",
                        "User not found.");
                }

                // Check if password already set
                if (!string.IsNullOrEmpty(user.PasswordHash))
                {
                    _logger.LogWarning("Attempt to set password for user with existing password: {Email}", user.Email);
                    return ApiResponse<SetPasswordResponseDto>.Failure(
                        "PASSWORD_ALREADY_SET",
                        "Password already set for this account.");
                }

                // Hash and set password
                var passwordHash = _passwordHasher.HashPassword(request.Password);
                user.UpdatePasswordHash(passwordHash);
                user.VerifyEmail(); // Mark email as verified

                // DON'T mark token as used yet - user still needs to choose plan
                // DON'T fully activate user yet - needs to complete onboarding

                // Save changes
                await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("User {Email} set password successfully", user.Email);

                return ApiResponse<SetPasswordResponseDto>.Success(
                    new SetPasswordResponseDto
                    {
                        Message = "Password set successfully. Please choose your subscription plan.",
                        NextStep = "choose_plan" // Tell frontend what's next
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting password for activation token");
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "SERVER_ERROR",
                    "An error occurred while setting the password.");
            }
        }
    }
}
