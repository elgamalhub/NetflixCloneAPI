using Portal.Application.Interfaces;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Portal.Application.UseCases.Profile.VerifyProfileOtp;

public class VerifyProfileOtpCommandHandler : IRequestHandler<VerifyProfileOtpCommand, ApiResponse<VerifyProfileOtpResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<VerifyProfileOtpCommandHandler> _logger;
    private readonly IJwtService _jwtService;

    public VerifyProfileOtpCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<VerifyProfileOtpCommandHandler> logger,
        IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<VerifyProfileOtpResponseDto>> Handle(
        VerifyProfileOtpCommand request,
        CancellationToken cancellationToken)
    {
        var profile = await _unitOfWork.ProfileRepository.GetProfileWithTypeAsync(request.ProfileId, cancellationToken);
        if (profile == null || profile.UserId != request.UserId)
        {
            return ApiResponse<VerifyProfileOtpResponseDto>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
        }
        var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return ApiResponse<VerifyProfileOtpResponseDto>.Failure("USER_NOT_FOUND", "User not found.");
        }
        var otp = await _unitOfWork.OtpRepository.GetValidOTPAsync(request.OtpCode, "ProfileUnlock", cancellationToken);
        if (otp == null || otp.UserId != request.UserId)
        {
            return ApiResponse<VerifyProfileOtpResponseDto>.Success(new VerifyProfileOtpResponseDto
            {
                IsValid = false,
                Message = "Invalid or expired OTP code."
            });
        }
        otp.MarkAsUsed();
        await _unitOfWork.OtpRepository.UpdateAsync(otp, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // Generate tokens and return profile details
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
        return ApiResponse<VerifyProfileOtpResponseDto>.Success(new VerifyProfileOtpResponseDto
        {
            IsValid = true,
            Message = "OTP verified successfully.",
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ProfileId = profile.Id,
            ProfileName = profile.Name,
            ProfileType = profile.ProfileType.DisplayName
        });
    }
}
