using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Persistence.Repositories
{
    public class MobileDownloadDeviceRepository : IMobileDownloadDeviceRepository
    {
        private readonly AppDbContext _context;
        public MobileDownloadDeviceRepository(AppDbContext context) { _context = context; }
        public async Task AddAsync(MobileDownloadDevice device, CancellationToken cancellationToken)
        {
            await _context.MobileDownloadDevices.AddAsync(device, cancellationToken);
        }
        public async Task<List<MobileDownloadDevice>> GetAllWithDownloadsAsync(CancellationToken cancellationToken)
        {
            return await _context.MobileDownloadDevices.Include(d => d.Downloads).ToListAsync(cancellationToken);
        }
        public async Task<List<MobileDownloadDevice>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.MobileDownloadDevices
                .Include(d => d.Downloads)
                .Where(d => d.UserId == userId)
                .ToListAsync(cancellationToken);
        }
        public async Task RemoveByIdAsync(Guid deviceId, CancellationToken cancellationToken)
        {
            var device = await _context.MobileDownloadDevices.FindAsync(new object[] { deviceId }, cancellationToken);
            if (device != null) _context.MobileDownloadDevices.Remove(device);
        }
    }

    public class MobileDownloadRepository : IMobileDownloadRepository
    {
        private readonly AppDbContext _context;
        public MobileDownloadRepository(AppDbContext context) { _context = context; }
        public async Task AddAsync(MobileDownload download, CancellationToken cancellationToken)
        {
            await _context.MobileDownloads.AddAsync(download, cancellationToken);
        }
    }
}
