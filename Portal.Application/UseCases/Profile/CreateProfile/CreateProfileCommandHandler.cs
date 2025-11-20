using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Profile.CreateProfile;

public class CreateProfileCommandHandler : IRequestHandler<CreateProfileCommand, ApiResponse<CreateProfileResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateProfileCommandHandler> _logger;

    public CreateProfileCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateProfileCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<CreateProfileResponseDto>> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.ProfileTypeId == Guid.Empty || string.IsNullOrWhiteSpace(request.Name))
        {
            return ApiResponse<CreateProfileResponseDto>.Failure("INVALID_INPUT", "Profile name and type are required.");
        }
        var profile = new Domain.Entities.Profile(
            id: Guid.NewGuid(),
            userId: request.UserId,
            name: request.Name,
            profileTypeId: request.ProfileTypeId,
            avatarUrl: request.AvatarUrl,
            isLocked: request.IsLocked,
            email: request.Email
        );
        await _unitOfWork.ProfileRepository.AddAsync(profile, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Profile {ProfileId} created for user {UserId}", profile.Id, profile.UserId);
        return ApiResponse<CreateProfileResponseDto>.Success(new CreateProfileResponseDto
        {
            ProfileId = profile.Id,
            Name = profile.Name,
            ProfileTypeId = profile.ProfileTypeId,
            AvatarUrl = profile.AvatarUrl,
            IsActive = profile.IsActive,
            IsLocked = profile.IsLocked,
            Email = profile.Email
        });
    }
}
