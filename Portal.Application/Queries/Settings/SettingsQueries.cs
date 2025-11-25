using MediatR;
using Portal.Application.DTOs.Settings;
using Portal.Shared.DTOs;
using System;

namespace Portal.Application.Queries.Settings
{
    public class GetAdminSettingsQuery : IRequest<ApiResponse<AdminSettingsDto>>
    {
    }

    public class GetProfileSettingsQuery : IRequest<ApiResponse<ProfileSettingsDto>>
    {
        public Guid ProfileId { get; set; }
    }
}
