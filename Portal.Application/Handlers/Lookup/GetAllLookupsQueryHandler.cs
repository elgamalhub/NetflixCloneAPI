using MediatR;
using Portal.Application.Queries.Lookup;
using Portal.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Lookup
{
  public class GetAllLookupsQueryHandler : IRequestHandler<GetAllLookupsQuery, List<LookupDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllLookupsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<LookupDto>> Handle(GetAllLookupsQuery request, CancellationToken cancellationToken)
        {
            var lookups = await _unitOfWork.LookupRepository.GetAllAsync(cancellationToken);
          return lookups.Select(l => new LookupDto { Id = l.Id, NameAr = l.NameAr, NameEn = l.NameEn, Type = l.Type }).ToList();
     }
    }
}
