using Portal.Application.Interfaces;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Profile.SelectProfile;

public class SelectProfileCommandHandler
    : IRequestHandler<SelectProfileCommand, ApiResponse<SelectProfileResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<SelectProfileCommandHandler> _logger;
    private readonly IEmailService _emailService;
    private readonly INotificationService _notificationService;

    public SelectProfileCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        ILogger<SelectProfileCommandHandler> logger,
        IEmailService emailService,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
        _emailService = emailService;
        _notificationService = notificationService;
    }

    public async Task<ApiResponse<SelectProfileResponseDto>> Handle(
        SelectProfileCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var profile = await _unitOfWork.ProfileRepository
                .GetProfileWithTypeAsync(request.ProfileId, cancellationToken);

            if (profile == null)
            {
                _logger.LogWarning("Profile {ProfileId} not found", request.ProfileId);
                return ApiResponse<SelectProfileResponseDto>.Failure(
                    "PROFILE_NOT_FOUND",
                    "Profile not found.");
            }

            if (profile.UserId != request.UserId)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to access profile {ProfileId} belonging to another user",
                    request.UserId,
                    request.ProfileId);
                return ApiResponse<SelectProfileResponseDto>.Failure(
                    "UNAUTHORIZED",
                    "You don't have access to this profile.");
            }

            if (!profile.IsActive)
            {
                _logger.LogWarning("Attempt to select inactive profile {ProfileId}", request.ProfileId);
                return ApiResponse<SelectProfileResponseDto>.Failure(
                    "PROFILE_INACTIVE",
                    "This profile is not active.");
            }

            var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                _logger.LogError("User {UserId} not found", request.UserId);
                return ApiResponse<SelectProfileResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // PIN-only logic for locked profiles
            if (profile.IsLocked)
            {
                // Do not send OTP or require OTP code
                // Just return a message indicating PIN code is required
                return ApiResponse<SelectProfileResponseDto>.Success(
                    new SelectProfileResponseDto
                    {
                        Message = "Profile is locked. Please enter your PIN code to unlock.",
                        ProfileId = profile.Id,
                        ProfileName = profile.Name,
                        ProfileType = profile.ProfileType.DisplayName
                    }
                );
            }
            // If not locked, skip PIN logic and authenticate

            var roles = new List<string> { user.Role?.Name ?? "User" };
            var accessToken = _jwtService.GenerateAccessTokenWithProfile(
                user.Id,
                user.Email,
                roles,
                profile.Id,
                profile.Name,
                profile.ProfileType.Name);
            var refreshToken = _jwtService.GenerateRefreshToken();
            var refreshTokenEntity = new Portal.Domain.Entities.RefreshToken(
                user.Id,
                refreshToken,
                7);
            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "User {UserId} selected profile {ProfileId} ({ProfileName})",
                user.Id,
                profile.Id,
                profile.Name);

            // Send notification to admins about profile selection
            try
            {
                var profileSelectionTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
                var notificationMessage = $"User '{user.Email}' selected profile '{profile.Name}' ({profile.ProfileType.DisplayName}) at {profileSelectionTime}";
                await _notificationService.SendToAdminsAsync(notificationMessage, cancellationToken);
            }
            catch (Exception ex)
            {
                // Log but don't fail the profile selection if notification fails
                _logger.LogWarning(ex, "Failed to send admin notification for profile selection");
            }

            return ApiResponse<SelectProfileResponseDto>.Success(
                new SelectProfileResponseDto
                {
                    Message = "Profile selected and authenticated.",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ProfileId = profile.Id,
                    ProfileName = profile.Name,
                    ProfileType = profile.ProfileType.DisplayName
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting profile {ProfileId} for user {UserId}",
                request.ProfileId, request.UserId);
            return ApiResponse<SelectProfileResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while selecting the profile.");
        }
    }
}
