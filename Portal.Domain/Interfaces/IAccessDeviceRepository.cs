using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
 public interface IAccessDeviceRepository
 {
 Task<List<AccessDevice>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
 Task AddAsync(AccessDevice device, CancellationToken cancellationToken);
 Task RemoveAllByUserIdAsync(Guid userId, CancellationToken cancellationToken);
 Task RemoveByIdAsync(Guid deviceId, CancellationToken cancellationToken);
 }
}
