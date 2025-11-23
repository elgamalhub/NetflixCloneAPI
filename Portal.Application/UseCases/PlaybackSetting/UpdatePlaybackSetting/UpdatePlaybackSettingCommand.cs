using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.PlaybackSetting.UpdatePlaybackSetting;

public class UpdatePlaybackSettingCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public bool AutoPlayNextEpisode { get; set; }
 public bool AutoPlayPreviews { get; set; }
 public Guid DataUsageId { get; set; }
}
