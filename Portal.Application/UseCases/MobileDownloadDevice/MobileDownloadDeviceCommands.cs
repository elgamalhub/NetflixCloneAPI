using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;

namespace Portal.Application.UseCases.MobileDownloadDevice
{
    public class AddMobileDeviceCommand : IRequest<Guid>
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class GetMobileDevicesQuery : IRequest<List<MobileDownloadDeviceDto>>
    {
        public Guid UserId { get; set; }
    }

    public class RemoveMobileDeviceCommand : IRequest<ApiResponse<object>>
    {
        public Guid UserId { get; set; }
        public Guid DeviceId { get; set; }
    }
}
