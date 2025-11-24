using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Application.UseCases.MobileDownloadDevice;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.MobileDownloadDevice
{
 public class AddMobileDeviceCommandHandler : IRequestHandler<AddMobileDeviceCommand, Guid>
 {
 private readonly IUnitOfWork _unitOfWork;
 public AddMobileDeviceCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<Guid> Handle(AddMobileDeviceCommand request, CancellationToken cancellationToken)
 {
 var device = new Portal.Domain.Entities.MobileDownloadDevice { Id = Guid.NewGuid(), UserId = request.UserId, Name = request.Name };
 await _unitOfWork.MobileDownloadDeviceRepository.AddAsync(device, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return device.Id;
 }
 }

 public class GetMobileDevicesQueryHandler : IRequestHandler<GetMobileDevicesQuery, List<MobileDownloadDeviceDto>>
 {
 private readonly IUnitOfWork _unitOfWork;
 public GetMobileDevicesQueryHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<List<MobileDownloadDeviceDto>> Handle(GetMobileDevicesQuery request, CancellationToken cancellationToken)
 {
 var devices = await _unitOfWork.MobileDownloadDeviceRepository.GetByUserIdAsync(request.UserId, cancellationToken);
 // Get all content IDs used in downloads
 var contentIds = devices.SelectMany(d => d.Downloads.Select(dl => dl.ContentId)).Distinct().ToList();
 // Query content names from ContentRepository
 var contents = await _unitOfWork.ContentRepository.FindAsync(c => contentIds.Contains(c.Id), cancellationToken);
 var contentDict = contents.ToDictionary(c => c.Id, c => c.TitleEn ?? c.TitleAr ?? "");
 return devices.Select(d => new MobileDownloadDeviceDto
 {
 Id = d.Id,
 Name = d.Name,
 Downloads = d.Downloads.Select(dl => new MobileDownloadDto
 {
 Id = dl.Id,
 ContentName = contentDict.TryGetValue(dl.ContentId, out var name) ? name : "",
 DownloadedAt = dl.DownloadedAt
 }).ToList()
 }).ToList();
 }
 }

 public class RemoveMobileDeviceCommandHandler : IRequestHandler<RemoveMobileDeviceCommand, ApiResponse<object>>
 {
 private readonly IUnitOfWork _unitOfWork;
 public RemoveMobileDeviceCommandHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
 public async Task<ApiResponse<object>> Handle(RemoveMobileDeviceCommand request, CancellationToken cancellationToken)
 {
 await _unitOfWork.MobileDownloadDeviceRepository.RemoveByIdAsync(request.DeviceId, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Device removed." });
 }
 }
}
