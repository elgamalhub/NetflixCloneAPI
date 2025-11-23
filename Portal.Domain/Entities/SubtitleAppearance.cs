using System;

namespace Portal.Domain.Entities;

public class SubtitleAppearance
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Guid FontId { get; set; }
    public Guid TextSizeId { get; set; }
    public Guid ShadowId { get; set; }
    public Guid BackgroundId { get; set; }
    public Guid WindowId { get; set; }

    public Profile Profile { get; set; }
}
