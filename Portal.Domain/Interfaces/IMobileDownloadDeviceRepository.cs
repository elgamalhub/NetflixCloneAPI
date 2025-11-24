using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
    public interface IMobileDownloadDeviceRepository
    {
        Task AddAsync(MobileDownloadDevice device, CancellationToken cancellationToken);
        Task<List<MobileDownloadDevice>> GetAllWithDownloadsAsync(CancellationToken cancellationToken);
        Task<List<MobileDownloadDevice>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
        Task RemoveByIdAsync(Guid deviceId, CancellationToken cancellationToken);
    }

    public interface IMobileDownloadRepository
    {
        Task AddAsync(MobileDownload download, CancellationToken cancellationToken);
    }
}
