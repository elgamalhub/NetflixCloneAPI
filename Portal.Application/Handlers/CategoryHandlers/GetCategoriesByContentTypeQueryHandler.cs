using MediatR;
using Portal.Application.Queries.CategoriesQueries;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.CategoryHandlers
{
    public class GetCategoriesByContentTypeQueryHandler : IRequestHandler<GetCategoriesByContentTypeQuery, List<CategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCategoriesByContentTypeQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CategoryDto>> Handle(GetCategoriesByContentTypeQuery request, CancellationToken cancellationToken)
        {
            var allCategories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);

            var filteredCategories = allCategories
                .Where(c => c.ContentTypeId == request.ContentTypeId)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    NameEn = c.NameEn,
                    NameAr = c.NameAr,
                    DescriptionEn = c.DescriptionEn,
                    DescriptionAr = c.DescriptionAr
                })
                .ToList();

            return filteredCategories;
        }
    }
}