using System;

namespace Portal.Application.DTOs.Profile;

public class CopyProfileResponseDto
{
    public Guid NewProfileId { get; set; }
    public string Message { get; set; } = string.Empty;
}