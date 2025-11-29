using MediatR;
using Portal.Application.Queries.ContentViewQueries;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ContentViewHandlers
{
    public class GetContentViewByIdQueryHandler : IRequestHandler<GetContentViewByIdQuery, ContentView>
    {
        private readonly IUnitOfWork _uow;

        public GetContentViewByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ContentView> Handle(GetContentViewByIdQuery request, CancellationToken cancellationToken)
        {
            return await _uow.ContentViewRepository.GetByIdAsync(request.Id);
        }
    }
}