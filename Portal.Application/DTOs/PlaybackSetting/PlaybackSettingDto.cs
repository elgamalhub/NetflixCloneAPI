namespace Portal.Application.DTOs.PlaybackSetting;

public class PlaybackSettingDto
{
 public bool AutoPlayNextEpisode { get; set; }
 public bool AutoPlayPreviews { get; set; }
 public Guid DataUsageId { get; set; }
 public string DataUsageName { get; set; } = string.Empty;
}
