using System;
using System.Collections.Generic;

namespace Portal.Application.DTOs.Account
{
 public class MobileDownloadDeviceDto
 {
 public Guid Id { get; set; }
 public string Name { get; set; } = string.Empty;
 public List<MobileDownloadDto> Downloads { get; set; } = new();
 }

 public class MobileDownloadDto
 {
 public Guid Id { get; set; }
 public string ContentName { get; set; } = string.Empty;
 public DateTime DownloadedAt { get; set; }
 }

 public class AddMobileDeviceRequestDto
 {
 public string Name { get; set; } = string.Empty;
 }
}
