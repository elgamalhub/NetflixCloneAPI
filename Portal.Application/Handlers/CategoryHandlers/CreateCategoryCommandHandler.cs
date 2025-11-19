using MediatR;
using Portal.Application.Commands.CategoryCommands;
using Portal.Application.Queries.CategoriesQueries;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreateCategoryResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateCategoryResult> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryId = Guid.NewGuid();

            var category = new Domain.Entities.Category(
                categoryId,
                request.NameEn,
                request.NameAr,
                request.DescriptionEn,
                request.DescriptionAr
            );

            await _unitOfWork.CategoryRepository.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateCategoryResult(categoryId, "Category created successfully", new CategoryDto
            {
                Id = categoryId,
                NameEn = request.NameEn,
                NameAr = request.NameAr,
                DescriptionEn = request.DescriptionEn,
                DescriptionAr = request.DescriptionAr
            });
        }
    }
}
