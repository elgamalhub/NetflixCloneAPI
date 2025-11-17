using MediatR;
using Portal.Domain.Enums;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Auth.GetRegistrationProgress;

/// <summary>
/// Get user's registration progress - Used for "Finish Up" button
/// </summary>
public class GetRegistrationProgressQuery : IRequest<ApiResponse<RegistrationProgressDto>>
{
    public Guid UserId { get; set; }
}