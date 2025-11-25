using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Persistence.Repositories
{
 public class LookupRepository : ILookupRepository
 {
 private readonly AppDbContext _context;
 public LookupRepository(AppDbContext context) { _context = context; }
 public async Task<List<Lookup>> GetByTypeAsync(string type, CancellationToken cancellationToken)
 {
 return await _context.Lookups.Where(l => l.Type == type).ToListAsync(cancellationToken);
 }
 public async Task<List<Lookup>> GetAllAsync(CancellationToken cancellationToken)
 {
 return await _context.Lookups.ToListAsync(cancellationToken);
 }
 }
}
