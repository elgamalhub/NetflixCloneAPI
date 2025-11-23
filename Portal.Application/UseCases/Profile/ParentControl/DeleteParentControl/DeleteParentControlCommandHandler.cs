using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.DeleteParentControl;

public class DeleteParentControlCommandHandler 
    : IRequestHandler<DeleteParentControlCommand, ApiResponse<object>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteParentControlCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<object>> Handle(
        DeleteParentControlCommand request, 
        CancellationToken cancellationToken)
    {
        var entity = (await _unitOfWork.ProfileParentControlRepository
            .FindAsync(x => x.ChosenProfileId == request.ChosenProfileId, cancellationToken))
            .FirstOrDefault();

        if (entity == null)
        {
            return ApiResponse<object>.Failure(
                "NOT_FOUND", 
                "Parent control not found");
        }

        await _unitOfWork.ProfileParentControlRepository.DeleteAsync(entity.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<object>.Success(new { Message = "Parent control deleted successfully" });
    }
}
