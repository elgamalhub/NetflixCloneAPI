using System;

namespace Portal.Application.DTOs.Admin;

public class AdminUserCreateDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}