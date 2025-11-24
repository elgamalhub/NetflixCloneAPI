using System;

namespace Portal.Domain.Entities
{
 public class AccessDevice
 {
 public Guid Id { get; set; }
 public Guid UserId { get; set; }
 public Guid? ProfileId { get; set; }
 public string DeviceType { get; set; } = string.Empty; // e.g. "PC Chrome", "LG Smart TV"
 public string BrowserOrApp { get; set; } = string.Empty; // e.g. "Web Browser", "Smart TV App"
 public DateTime LastWatchedAt { get; set; }
 public string LastWatchedProfileName { get; set; } = string.Empty;
 public string DeviceIdentifier { get; set; } = string.Empty; // e.g. user agent or device token
 public bool IsCurrentDevice { get; set; }
 }
}
