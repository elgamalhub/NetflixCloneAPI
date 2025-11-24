using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Portal.Infrastructure.Persistence.Repositories
{
 public class AccessDeviceRepository : IAccessDeviceRepository
 {
 private readonly AppDbContext _context;
 public AccessDeviceRepository(AppDbContext context) { _context = context; }
 public async Task<List<AccessDevice>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
 {
 return await _context.AccessDevices.Where(d => d.UserId == userId).ToListAsync(cancellationToken);
 }
 public async Task AddAsync(AccessDevice device, CancellationToken cancellationToken)
 {
 await _context.AccessDevices.AddAsync(device, cancellationToken);
 }
 public async Task RemoveAllByUserIdAsync(Guid userId, CancellationToken cancellationToken)
 {
 var devices = _context.AccessDevices.Where(d => d.UserId == userId);
 _context.AccessDevices.RemoveRange(devices);
 }
 public async Task RemoveByIdAsync(Guid deviceId, CancellationToken cancellationToken)
 {
 var device = await _context.AccessDevices.FindAsync(new object[] { deviceId }, cancellationToken);
 if (device != null) _context.AccessDevices.Remove(device);
 }
 }
}
