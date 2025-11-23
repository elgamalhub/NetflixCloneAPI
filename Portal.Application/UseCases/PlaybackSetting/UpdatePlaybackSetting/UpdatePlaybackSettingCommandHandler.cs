using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.PlaybackSetting.UpdatePlaybackSetting;

public class UpdatePlaybackSettingCommandHandler : IRequestHandler<UpdatePlaybackSettingCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public UpdatePlaybackSettingCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(UpdatePlaybackSettingCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var setting = (await _unitOfWork.PlaybackSettingRepository.FindAsync(s => s.ProfileId == request.ProfileId, cancellationToken)).FirstOrDefault();
 if (setting == null)
 {
 setting = new Portal.Domain.Entities.PlaybackSetting
 {
 Id = Guid.NewGuid(),
 ProfileId = request.ProfileId,
 AutoPlayNextEpisode = request.AutoPlayNextEpisode,
 AutoPlayPreviews = request.AutoPlayPreviews,
 DataUsageId = request.DataUsageId
 };
 await _unitOfWork.PlaybackSettingRepository.AddAsync(setting, cancellationToken);
 }
 else
 {
 setting.AutoPlayNextEpisode = request.AutoPlayNextEpisode;
 setting.AutoPlayPreviews = request.AutoPlayPreviews;
 setting.DataUsageId = request.DataUsageId;
 await _unitOfWork.PlaybackSettingRepository.UpdateAsync(setting, cancellationToken);
 }
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Playback setting updated." });
 }
}
