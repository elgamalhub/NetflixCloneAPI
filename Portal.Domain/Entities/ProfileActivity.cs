using System;

namespace Portal.Domain.Entities;

public class ProfileActivity
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }
    public DateTime ViewDate { get; set; }

    public Profile Profile { get; set; }
    public Content Content { get; set; }
}
