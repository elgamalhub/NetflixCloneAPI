using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.CreateParentControl;

public class CreateParentControlCommandHandler 
    : IRequestHandler<CreateParentControlCommand, ApiResponse<CreateParentControlResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateParentControlCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<CreateParentControlResponseDto>> Handle(
        CreateParentControlCommand request, 
        CancellationToken cancellationToken)
    {
        // Check if parent control already exists
        var existing = (await _unitOfWork.ProfileParentControlRepository
            .FindAsync(x => x.ProfileId == request.ProfileId && x.ChosenProfileId == request.ChosenProfileId, cancellationToken))
            .FirstOrDefault();

        ProfileParentControl entity;

        if (existing != null)
        {
            // Update existing record
            existing.AgeRate = request.AgeRate;
            existing.Restriction = request.Restriction;
            existing.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.ProfileParentControlRepository.UpdateAsync(existing, cancellationToken);
            entity = existing;
        }
        else
        {
            // Insert new record
            entity = new ProfileParentControl
            {
                Id = Guid.NewGuid(),
                ProfileId = request.ProfileId,
                ChosenProfileId = request.ChosenProfileId,
                AgeRate = request.AgeRate,
                Restriction = request.Restriction,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            await _unitOfWork.ProfileParentControlRepository.AddAsync(entity, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CreateParentControlResponseDto
        {
            Id = entity.Id,
            ProfileId = entity.ProfileId,
            ChosenProfileId = entity.ChosenProfileId,
            AgeRate = entity.AgeRate,
            Restriction = entity.Restriction,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        return ApiResponse<CreateParentControlResponseDto>.Success(response);
    }
}
