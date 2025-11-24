using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;

namespace Portal.Application.UseCases.AccessDevice
{
    public class GetAccessDevicesQuery : IRequest<List<AccessDeviceDto>>
    {
        public Guid UserId { get; set; }
    }

    public class SaveAccessDeviceCommand : IRequest<ApiResponse<object>>
    {
        public Guid UserId { get; set; }
        public SaveAccessDeviceRequestDto Dto { get; set; }
    }

    public class SignOutAllDeviceCommand : IRequest<ApiResponse<object>>
    {
        public Guid UserId { get; set; }
    }

    public class SignOutDeviceCommand : IRequest<ApiResponse<object>>
    {
        public Guid UserId { get; set; }
        public Guid DeviceId { get; set; }
    }
}
