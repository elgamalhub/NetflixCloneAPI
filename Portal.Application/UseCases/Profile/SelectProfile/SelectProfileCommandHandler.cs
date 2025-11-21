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

    public SelectProfileCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        ILogger<SelectProfileCommandHandler> logger,
        IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
        _emailService = emailService;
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

            // OTP logic for locked profiles
            if (profile.IsLocked)
            {
                if (string.IsNullOrWhiteSpace(request.OtpCode))
                {
                    // No OTP provided, send OTP and return message
                    var otpEmail = profile.Email ?? user.Email;
                    var otpCode = new Random().Next(100000, 999999).ToString();
                    var otp = new OTP(user.Id, otpCode, 5) { Purpose = "ProfileUnlock" };
                    await _unitOfWork.OtpRepository.AddAsync(otp, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await _emailService.SendOtpEmailAsync(otpEmail, otpCode, cancellationToken);
                    _logger.LogInformation("OTP sent to {Email} for unlocking profile {ProfileId}", otpEmail, profile.Id);
                    return ApiResponse<SelectProfileResponseDto>.Success(
                        new SelectProfileResponseDto
                        {
                            Message = $"Profile is locked. OTP has been sent to {otpEmail}.",
                            Otp = otpCode,
                            ProfileId = profile.Id,
                            ProfileName = profile.Name,
                            ProfileType = profile.ProfileType.DisplayName
                        }
                    );
                }
                else
                {
                    // OTP provided, validate it
                    var otp = await _unitOfWork.OtpRepository.GetValidOTPAsync(request.OtpCode, "ProfileUnlock", cancellationToken);
                    if (otp == null || otp.UserId != user.Id)
                    {
                        _logger.LogWarning("Invalid OTP for unlocking profile {ProfileId}", profile.Id);
                        return ApiResponse<SelectProfileResponseDto>.Failure(
                            "INVALID_OTP",
                            "Invalid or expired OTP code.");
                    }
                    otp.MarkAsUsed();
                    await _unitOfWork.OtpRepository.UpdateAsync(otp, cancellationToken);
                    // Optionally unlock the profile here if needed
                }
            }
            // If not locked, skip OTP logic and authenticate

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
            return ApiResponse<SelectProfileResponseDto>.Success(
                new SelectProfileResponseDto
                {
                    Message = profile.IsLocked ? "Profile unlocked and authenticated." : "Profile selected and authenticated.",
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
