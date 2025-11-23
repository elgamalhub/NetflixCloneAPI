namespace Portal.Application.DTOs.PlaybackSetting;

public class UpdatePlaybackSettingDto
{
 public bool AutoPlayNextEpisode { get; set; }
 public bool AutoPlayPreviews { get; set; }
 public Guid DataUsageId { get; set; }
}
