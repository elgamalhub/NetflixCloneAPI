using MediatR;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.PlaybackSetting;

namespace Portal.Application.UseCases.PlaybackSetting.GetPlaybackSetting;

public class GetPlaybackSettingQuery : IRequest<ApiResponse<PlaybackSettingDto>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
}
