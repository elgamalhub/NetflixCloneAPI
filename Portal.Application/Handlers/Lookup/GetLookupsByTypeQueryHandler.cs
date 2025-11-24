using MediatR;
using Portal.Application.Queries.Lookup;
using Portal.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Lookup
{
    public class GetLookupsByTypeQueryHandler : IRequestHandler<GetLookupsByTypeQuery, List<LookupDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetLookupsByTypeQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<LookupDto>> Handle(GetLookupsByTypeQuery request, CancellationToken cancellationToken)
        {
            var lookups = await _unitOfWork.LookupRepository.GetByTypeAsync(request.Type, cancellationToken);
            return lookups.Select(l => new LookupDto { Id = l.Id, NameAr = l.NameAr, NameEn = l.NameEn, Type = l.Type }).ToList();
        }
    }
}
