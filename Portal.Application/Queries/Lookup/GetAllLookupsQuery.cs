using MediatR;
using Portal.Application.Queries.Lookup;
using System.Collections.Generic;

namespace Portal.Application.Queries.Lookup
{
    public class GetAllLookupsQuery : IRequest<List<LookupDto>>
    {
    }
}
