using System;

namespace Portal.Domain.Entities;

public class PlaybackSetting
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public bool AutoPlayNextEpisode { get; set; }
    public bool AutoPlayPreviews { get; set; }
    public Guid DataUsageId { get; set; }

    public Profile Profile { get; set; }
    public DataUsageLookup DataUsage { get; set; }
}
