using System;

namespace Portal.Application.DTOs.Admin;

public class UserListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty; // fallback to email when full name not present
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public int PaymentCount { get; set; }
    public SubscriptionInfoDto? SubscriptionPlan { get; set; }
    public List<ProfileInfoDto> Profiles { get; set; } = new();
}

public class SubscriptionInfoDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProfileInfoDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}