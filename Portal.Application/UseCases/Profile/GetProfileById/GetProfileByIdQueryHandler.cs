using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.Profile;

namespace Portal.Application.UseCases.Profile.GetProfileById;

public class GetProfileByIdQueryHandler : IRequestHandler<GetProfileByIdQuery, ApiResponse<ProfileDetailsDto>>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetProfileByIdQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<ProfileDetailsDto>> Handle(GetProfileByIdQuery request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<ProfileDetailsDto>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var dto = new ProfileDetailsDto
 {
 Id = profile.Id,
 UserId = profile.UserId,
 Name = profile.Name,
 Email = profile.Email,
 GameHandler = profile.GameHandler,
 IsActive = profile.IsActive,
 IsLocked = profile.IsLocked,
 AvatarUrl = profile.AvatarUrl,
 DisplayLanguage = profile.DisplayLanguage,
 AudioLanguage = profile.AudioLanguage,
 ProfileTypeId = profile.ProfileTypeId,
 CreatedAt = profile.CreatedAt,
 ModifiedAt = profile.ModifiedAt,
 PinCode = profile.PinCode,
 };
 return ApiResponse<ProfileDetailsDto>.Success(dto);
 }
}
