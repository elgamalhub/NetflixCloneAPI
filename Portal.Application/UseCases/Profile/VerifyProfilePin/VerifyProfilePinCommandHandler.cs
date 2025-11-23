using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Portal.Shared.DTOs;
using Portal.Application.UseCases.Profile.VerifyProfilePin;
using Portal.Domain.Interfaces;
using Portal.Application.Interfaces;
using System.Collections.Generic;

namespace Portal.Application.UseCases.Profile.VerifyProfilePin
{
    public class VerifyProfilePinCommandHandler : IRequestHandler<VerifyProfilePinCommand, ApiResponse<VerifyProfilePinResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        public VerifyProfilePinCommandHandler(IUnitOfWork unitOfWork, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
        }

        public async Task<ApiResponse<VerifyProfilePinResponseDto>> Handle(VerifyProfilePinCommand request, CancellationToken cancellationToken)
        {
            var profile = await _unitOfWork.ProfileRepository.GetProfileWithTypeAsync(request.ProfileId, cancellationToken);
            if (profile == null)
            {
                return ApiResponse<VerifyProfilePinResponseDto>.Failure("PROFILE_NOT_FOUND", "Profile not found.");
            }
            if (string.IsNullOrEmpty(profile.PinCode))
            {
                return ApiResponse<VerifyProfilePinResponseDto>.Failure("PIN_NOT_SET", "Pin code not set for this profile.");
            }
            if (profile.PinCode != request.PinCode)
            {
                return ApiResponse<VerifyProfilePinResponseDto>.Failure("INVALID_PIN", "Invalid pin code.");
            }
            // Fetch user
            var user = await _unitOfWork.UserRepository.GetByIdAsync(profile.UserId, cancellationToken);
            if (user == null)
            {
                return ApiResponse<VerifyProfilePinResponseDto>.Failure("USER_NOT_FOUND", "User not found.");
            }
            // Generate tokens and return profile details
            var roles = new List<string> { user.Role?.Name ?? "User" };
            var accessToken = _jwtService.GenerateAccessTokenWithProfile(
                user.Id,
                user.Email,
                roles,
                profile.Id,
                profile.Name,
                profile.ProfileType.DisplayName);
            var refreshToken = _jwtService.GenerateRefreshToken();
            var refreshTokenEntity = new Portal.Domain.Entities.RefreshToken(
                user.Id,
                refreshToken,
                7);
            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<VerifyProfilePinResponseDto>.Success(new VerifyProfilePinResponseDto
            {
                IsAuthenticated = true,
                Message = "Pin verified successfully.",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ProfileId = profile.Id,
                ProfileName = profile.Name,
                ProfileType = profile.ProfileType.DisplayName
            });
        }
    }
}
