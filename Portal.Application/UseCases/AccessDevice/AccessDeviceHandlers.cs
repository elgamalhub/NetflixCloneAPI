using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Account;
using Portal.Application.UseCases.AccessDevice;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.AccessDevice
{
    public class GetAccessDevicesQueryHandler : IRequestHandler<GetAccessDevicesQuery, List<AccessDeviceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAccessDevicesQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
        public async Task<List<AccessDeviceDto>> Handle(GetAccessDevicesQuery request, CancellationToken cancellationToken)
        {
            var devices = await _unitOfWork.AccessDeviceRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            return devices.Select(d => new AccessDeviceDto
            {
                Id = d.Id,
                DeviceType = d.DeviceType,
                BrowserOrApp = d.BrowserOrApp,
                LastWatchedAt = d.LastWatchedAt,
                LastWatchedProfileName = d.LastWatchedProfileName,
                DeviceIdentifier = d.DeviceIdentifier,
                IsCurrentDevice = d.IsCurrentDevice
            }).ToList();
        }
    }

    public class SaveAccessDeviceCommandHandler : IRequestHandler<SaveAccessDeviceCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public SaveAccessDeviceCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
        public async Task<ApiResponse<object>> Handle(SaveAccessDeviceCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            var device = new Portal.Domain.Entities.AccessDevice
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                ProfileId = dto.ProfileId,
                DeviceType = dto.DeviceType,
                BrowserOrApp = dto.BrowserOrApp,
                LastWatchedAt = dto.LastWatchedAt,
                LastWatchedProfileName = dto.LastWatchedProfileName,
                DeviceIdentifier = dto.DeviceIdentifier,
                IsCurrentDevice = dto.IsCurrentDevice
            };
            await _unitOfWork.AccessDeviceRepository.AddAsync(device, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<object>.Success(new { Message = "Device saved." });
        }
    }

    public class SignOutAllDeviceCommandHandler : IRequestHandler<SignOutAllDeviceCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public SignOutAllDeviceCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
        public async Task<ApiResponse<object>> Handle(SignOutAllDeviceCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.AccessDeviceRepository.RemoveAllByUserIdAsync(request.UserId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<object>.Success(new { Message = "Signed out all devices." });
        }
    }

    public class SignOutDeviceCommandHandler : IRequestHandler<SignOutDeviceCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public SignOutDeviceCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
        public async Task<ApiResponse<object>> Handle(SignOutDeviceCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.AccessDeviceRepository.RemoveByIdAsync(request.DeviceId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<object>.Success(new { Message = "Signed out device." });
        }
    }
}
