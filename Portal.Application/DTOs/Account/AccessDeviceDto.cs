using System;

namespace Portal.Application.DTOs.Account
{
 public class AccessDeviceDto
 {
 public Guid Id { get; set; }
 public string DeviceType { get; set; } = string.Empty;
 public string BrowserOrApp { get; set; } = string.Empty;
 public DateTime LastWatchedAt { get; set; }
 public string LastWatchedProfileName { get; set; } = string.Empty;
 public string DeviceIdentifier { get; set; } = string.Empty;
 public bool IsCurrentDevice { get; set; }
 }

 public class SaveAccessDeviceRequestDto
 {
 public Guid? ProfileId { get; set; }
 public string DeviceType { get; set; } = string.Empty;
 public string BrowserOrApp { get; set; } = string.Empty;
 public string DeviceIdentifier { get; set; } = string.Empty;
 public string LastWatchedProfileName { get; set; } = string.Empty;
 public DateTime LastWatchedAt { get; set; }
 public bool IsCurrentDevice { get; set; }
 }

 public class SignOutDeviceRequestDto
 {
 public Guid DeviceId { get; set; }
 }
}
