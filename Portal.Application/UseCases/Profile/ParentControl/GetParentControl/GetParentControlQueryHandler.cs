using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.GetParentControl;

public class GetParentControlQueryHandler 
    : IRequestHandler<GetParentControlQuery, ApiResponse<GetParentControlResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetParentControlQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<GetParentControlResponseDto>> Handle(
        GetParentControlQuery request, 
        CancellationToken cancellationToken)
    {
        if (request.ChosenProfileId == Guid.Empty)
        {
            return ApiResponse<GetParentControlResponseDto>.Failure(
                "INVALID_INPUT", 
                "chosenProfileId is required and must be a valid Guid");
        }

        var entity = (await _unitOfWork.ProfileParentControlRepository
            .FindAsync(x => x.ChosenProfileId == request.ChosenProfileId, cancellationToken))
            .FirstOrDefault();

        if (entity == null)
        {
            return ApiResponse<GetParentControlResponseDto>.Failure(
                "NOT_FOUND",
                "Parent control settings not found for this profile");
        }

        var response = new GetParentControlResponseDto
        {
            Id = entity.Id,
            ProfileId = entity.ProfileId,
            ChosenProfileId = entity.ChosenProfileId,
            AgeRate = entity.AgeRate,
            Restriction = entity.Restriction,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        return ApiResponse<GetParentControlResponseDto>.Success(response);
    }
}
