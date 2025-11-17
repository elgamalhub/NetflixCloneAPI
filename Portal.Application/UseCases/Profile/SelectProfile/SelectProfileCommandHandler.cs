using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.SelectProfile;

public class SelectProfileCommandHandler
    : IRequestHandler<SelectProfileCommand, ApiResponse<SelectProfileResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
  private readonly IJwtService _jwtService;
    private readonly ILogger<SelectProfileCommandHandler> _logger;

 public SelectProfileCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
   ILogger<SelectProfileCommandHandler> logger)
    {
   _unitOfWork = unitOfWork;
        _jwtService = jwtService;
   _logger = logger;
    }

    public async Task<ApiResponse<SelectProfileResponseDto>> Handle(
      SelectProfileCommand request,
     CancellationToken cancellationToken)
    {
        try
    {
       // Verify profile exists and belongs to user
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

     // Get user with roles
   var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
   if (user == null)
   {
      _logger.LogError("User {UserId} not found", request.UserId);
       return ApiResponse<SelectProfileResponseDto>.Failure(
               "USER_NOT_FOUND",
           "User not found.");
            }

         // Get user roles (simplified - adjust based on your role system)
   var roles = new List<string> { user.Role?.Name ?? "User" };

  // Generate new tokens with profile information
            var accessToken = _jwtService.GenerateAccessTokenWithProfile(
  user.Id,
   user.Email,
         roles,
         profile.Id,
 profile.Name,
                profile.ProfileType.Name);

          var refreshToken = _jwtService.GenerateRefreshToken();

            // Save refresh token - constructor takes int expiryDays
            var refreshTokenEntity = new Portal.Domain.Entities.RefreshToken(
    user.Id,
     refreshToken,
                7); // 7 days expiry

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
