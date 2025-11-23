using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.PlaybackSetting;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.PlaybackSetting.GetPlaybackSetting;

public class GetPlaybackSettingQueryHandler : IRequestHandler<GetPlaybackSettingQuery, ApiResponse<PlaybackSettingDto>>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetPlaybackSettingQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<PlaybackSettingDto>> Handle(GetPlaybackSettingQuery request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<PlaybackSettingDto>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var setting = (await _unitOfWork.PlaybackSettingRepository.FindAsync(s => s.ProfileId == request.ProfileId, cancellationToken)).FirstOrDefault();
 if (setting == null)
 return ApiResponse<PlaybackSettingDto>.Failure("PLAYBACK_NOT_FOUND", "Playback setting not found for profile.");
 var dataUsage = await _unitOfWork.DataUsageLookupRepository.GetByIdAsync(setting.DataUsageId, cancellationToken);
 var dto = new PlaybackSettingDto
 {
 AutoPlayNextEpisode = setting.AutoPlayNextEpisode,
 AutoPlayPreviews = setting.AutoPlayPreviews,
 DataUsageId = setting.DataUsageId,
 DataUsageName = dataUsage?.Name ?? string.Empty
 };
 return ApiResponse<PlaybackSettingDto>.Success(dto);
 }
}
