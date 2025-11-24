using MediatR;
using Portal.Application.DTOs.Admin;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public class CreateAdminUserCommand : IRequest<ApiResponse<AdminUserCreateDto>>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
}