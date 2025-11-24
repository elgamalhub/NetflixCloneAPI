using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Profile;
using Portal.Application.UseCases.Profile.GetUserProfiles;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.GetUserProfiles;

public class GetUserProfilesQueryHandler
    : IRequestHandler<GetUserProfilesQuery, ApiResponse<GetUserProfilesResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetUserProfilesQueryHandler> _logger;

    public GetUserProfilesQueryHandler(
        IUnitOfWork unitOfWork,
        ILogger<GetUserProfilesQueryHandler> logger)
    {
 _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<GetUserProfilesResponseDto>> Handle(
        GetUserProfilesQuery request,
  CancellationToken cancellationToken)
    {
        try
        {
          // Get user's profiles
            var profiles = await _unitOfWork.ProfileRepository
        .GetUserProfilesAsync(request.UserId, cancellationToken);

  var profileDtos = profiles.Select(p => new ProfileDto
        {
       Id = p.Id,
   Name = p.Name,
                ProfileType = p.ProfileType.DisplayName,
          ProfileTypeId = p.ProfileTypeId,
                IsActive = p.IsActive,
          AvatarUrl = p.AvatarUrl,
          IsLocked = p.IsLocked,
          IsPrimary = p.IsPrimary // Ensure IsPrimary is mapped
  }).ToList();

            _logger.LogInformation(
          "Retrieved {Count} profiles for user {UserId}",
       profileDtos.Count,
     request.UserId);

 return ApiResponse<GetUserProfilesResponseDto>.Success(
    new GetUserProfilesResponseDto
       {
         Profiles = profileDtos
      });
     }
        catch (Exception ex)
   {
            _logger.LogError(ex, "Error retrieving profiles for user {UserId}", request.UserId);
    return ApiResponse<GetUserProfilesResponseDto>.Failure(
        "SERVER_ERROR",
 "An error occurred while retrieving profiles.");
    }
    }
}
