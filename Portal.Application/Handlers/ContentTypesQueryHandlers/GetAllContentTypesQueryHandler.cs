using MediatR;
using Portal.Application.Queries.ContentTypeQueries;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.ContentTypesQueryHandlers
{
    public class GetAllContentTypesQueryHandler : IRequestHandler<GetAllContentTypesQuery, List<ContentTypeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllContentTypesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ContentTypeDto>> Handle(GetAllContentTypesQuery request, CancellationToken cancellationToken)
        {
            var contentTypes = await _unitOfWork.ContentTypeRepository.GetAllAsync(cancellationToken);

            return contentTypes.Select(ct => new ContentTypeDto
            {
                Id = ct.Id,
                NameEn = ct.NameEn,
                NameAr = ct.NameAr
            }).ToList();
        }
    }
}
