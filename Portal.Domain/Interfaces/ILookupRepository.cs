using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Domain.Interfaces
{
 public interface ILookupRepository
 {
 Task<List<Lookup>> GetByTypeAsync(string type, CancellationToken cancellationToken);
 Task<List<Lookup>> GetAllAsync(CancellationToken cancellationToken);
 }
}
