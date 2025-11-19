using MediatR;
using Portal.Application.Commands.CategoryCommands;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.CategoryHandlers
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, ApiResponse<DeleteCategoryResult>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApiResponse<DeleteCategoryResult>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.CategoryRepository.GetByIdAsync(request.Id, cancellationToken);
                if (category == null)
                {
                    return ApiResponse<DeleteCategoryResult>.Failure("Not_Found", $"Category with ID {request.Id} not found.");
                }
                await _unitOfWork.CategoryRepository.DeleteAsync(category, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                var result = new DeleteCategoryResult("Category deleted successfully.");
                return ApiResponse<DeleteCategoryResult>.Success(result);
            }
            catch (Exception ex)
            {
                return ApiResponse<DeleteCategoryResult>.Failure("Error", ex.Message);
            }
        }
    }
}
