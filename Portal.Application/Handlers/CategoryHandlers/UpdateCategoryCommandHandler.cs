using MediatR;
using Portal.Application.Commands.CategoryCommands;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Handlers.CategoryHandlers
{
    
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, ApiResponse<UpdateCategoryResult>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApiResponse<UpdateCategoryResult>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.CategoryRepository.GetByIdAsync(request.Id, cancellationToken);
                if (category == null)
                {
                    return ApiResponse<UpdateCategoryResult>.Failure("Not_Found", $"Category with ID {request.Id} not found.");
                }
                category.Update(request.NameEn, request.NameAr, request.DescriptionEn, request.DescriptionAr);

                await _unitOfWork.CategoryRepository.UpdateAsync(category, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var result = new UpdateCategoryResult(category.Id, "Category updated successfully.");
                return ApiResponse<UpdateCategoryResult>.Success(result);
            }
            catch (Exception ex)
            {
                return ApiResponse<UpdateCategoryResult>.Failure("Error", ex.Message);
            }
        }
    }
}
