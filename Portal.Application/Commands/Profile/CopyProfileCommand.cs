using MediatR;
using Portal.Application.DTOs.Profile;
using Portal.Shared.DTOs;
using System;

namespace Portal.Application.Commands.Profile.CopyProfile;

public class CopyProfileCommand : IRequest<ApiResponse<CopyProfileResponseDto>>
{
    public Guid ProfileId { get; set; }
    public string AccountEmail { get; set; } = string.Empty;
}