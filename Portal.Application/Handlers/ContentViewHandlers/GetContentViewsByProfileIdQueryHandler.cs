using MediatR;
using Portal.Application.Queries.ContentViewQueries;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ContentViewHandlers
{
    public class GetContentViewsQueryHandler : IRequestHandler<GetContentViewsQuery, List<ContentView>>
    {
        private readonly IUnitOfWork _uow;

        public GetContentViewsQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ContentView>> Handle(GetContentViewsQuery request, CancellationToken cancellationToken)
        {
            // Get all content views
            var views = await _uow.ContentViewRepository.GetAllAsync();

            // Filter by ProfileId (required)
            var filteredViews = views.Where(v => v.ProfileId == request.ProfileId);

            // Filter by ContentId if provided (optional)
            if (request.ContentId.HasValue)
            {
                filteredViews = filteredViews.Where(v => v.ContentId == request.ContentId.Value);
            }

            // Order by most recent first
            return filteredViews
                .OrderByDescending(v => v.WatchedAt)
                .ToList();
        }
    }
}