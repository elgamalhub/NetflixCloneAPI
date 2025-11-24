using System;
using System.Collections.Generic;

namespace Portal.Domain.Entities
{
    public class MobileDownloadDevice
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } // Link to User
        public string Name { get; set; } = string.Empty;
        public ICollection<MobileDownload> Downloads { get; set; } = new List<MobileDownload>();
    }

    public class MobileDownload
    {
        public Guid Id { get; set; }
        public Guid MobileDeviceId { get; set; }
        public MobileDownloadDevice MobileDevice { get; set; } = null!;
        public Guid ContentId { get; set; }
        public DateTime DownloadedAt { get; set; }
    }
}
