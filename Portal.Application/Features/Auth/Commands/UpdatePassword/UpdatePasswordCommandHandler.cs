using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Features.Auth.Commands.UpdatePassword;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.UpdatePassword;

public class UpdatePasswordCommandHandler : IRequestHandler<UpdatePasswordCommand, ApiResponse<UpdatePasswordResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UpdatePasswordCommandHandler> _logger;

    public UpdatePasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ILogger<UpdatePasswordCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<ApiResponse<UpdatePasswordResponseDto>> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            _logger.LogWarning("UpdatePasswordCommand: missing UserId");
            return ApiResponse<UpdatePasswordResponseDto>.Failure("INVALID_INPUT", "UserId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
        {
            _logger.LogWarning("UpdatePasswordCommand: missing passwords");
            return ApiResponse<UpdatePasswordResponseDto>.Failure("INVALID_INPUT", "Current and New passwords are required.");
        }

        try
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("UpdatePasswordCommand: account not found {UserId}", request.UserId);
                return ApiResponse<UpdatePasswordResponseDto>.Failure("ACCOUNT_NOT_FOUND", "Account not found.");
            }

            // Verify provided current password matches stored hash
            var isCurrentValid = _passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash);
            if (!isCurrentValid)
            {
                _logger.LogWarning("UpdatePasswordCommand: invalid current password for user {UserId}", user.Id);
                return ApiResponse<UpdatePasswordResponseDto>.Failure("INVALID_CURRENT_PASSWORD", "Current password is incorrect.");
            }

            // Ensure new password differs from current
            if (string.Equals(request.CurrentPassword, request.NewPassword, StringComparison.Ordinal))
            {
                _logger.LogWarning("UpdatePasswordCommand: new password equals current for user {UserId}", user.Id);
                return ApiResponse<UpdatePasswordResponseDto>.Failure("SAME_PASSWORD", "New password must be different from current password.");
            }

            // Hash and update
            var newHash = _passwordHasher.HashPassword(request.NewPassword);
            user.UpdatePasswordHash(newHash);

            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Password updated for user {UserId}", user.Id);

            var dto = new UpdatePasswordResponseDto
            {
                IsUpdated = true,
                Message = "Password updated successfully."
            };

            return ApiResponse<UpdatePasswordResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating password for user {UserId}", request.UserId);
            return ApiResponse<UpdatePasswordResponseDto>.Failure("SERVER_ERROR", "An error occurred while updating the password.");
        }
    }
}