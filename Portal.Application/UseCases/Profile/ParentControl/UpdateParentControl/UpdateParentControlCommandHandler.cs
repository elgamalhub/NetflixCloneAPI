using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.UpdateParentControl;

public class UpdateParentControlCommandHandler 
    : IRequestHandler<UpdateParentControlCommand, ApiResponse<UpdateParentControlResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateParentControlCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<UpdateParentControlResponseDto>> Handle(
        UpdateParentControlCommand request, 
        CancellationToken cancellationToken)
    {
        var entity = (await _unitOfWork.ProfileParentControlRepository
            .FindAsync(x => x.ProfileId == request.ProfileId && x.ChosenProfileId == request.ChosenProfileId, cancellationToken))
            .FirstOrDefault();

        if (entity == null)
        {
            return ApiResponse<UpdateParentControlResponseDto>.Failure(
                "NOT_FOUND", 
                "Parent control not found");
        }

        entity.AgeRate = request.AgeRate;
        entity.Restriction = request.Restriction;
        entity.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.ProfileParentControlRepository.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new UpdateParentControlResponseDto
        {
            Id = entity.Id,
            ProfileId = entity.ProfileId,
            ChosenProfileId = entity.ChosenProfileId,
            AgeRate = entity.AgeRate,
            Restriction = entity.Restriction,
            UpdatedAt = entity.UpdatedAt
        };

        return ApiResponse<UpdateParentControlResponseDto>.Success(response);
    }
}
