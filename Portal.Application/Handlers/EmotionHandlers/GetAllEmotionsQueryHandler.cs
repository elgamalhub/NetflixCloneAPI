using MediatR;
using Portal.Application.Queries.EmotionQueries;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.EmotionHandlers
{
    public class GetAllEmotionsQueryHandler : IRequestHandler<GetAllEmotionsQuery, List<EmotionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllEmotionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<EmotionDto>> Handle(GetAllEmotionsQuery request, CancellationToken cancellationToken)
        {
            var emotions = await _unitOfWork.EmotionRepository.GetAllAsync(cancellationToken);

            return emotions
                .OrderBy(e => e.DisplayOrder)
                .Select(e => new EmotionDto
                {
                    Id = e.Id,
                    NameEn = e.NameEn,
                    NameAr = e.NameAr,
                    Icon = e.Icon,
                    DisplayOrder = e.DisplayOrder
                })
                .ToList();
        }
    }
}
