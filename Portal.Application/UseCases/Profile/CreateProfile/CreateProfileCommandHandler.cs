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
        // Check if user is admin
        var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user != null && user.RoleId == Guid.Parse("11111111-1111-1111-1111-111111111111"))
            return ApiResponse<CreateProfileResponseDto>.Failure("ADMIN_PROFILE_FORBIDDEN", "Admin accounts cannot have profiles.");

        // Check max profiles
        var profiles = await _unitOfWork.ProfileRepository.FindAsync(p => p.UserId == request.UserId, cancellationToken);
        if (profiles.Count() >= 5)
            return ApiResponse<CreateProfileResponseDto>.Failure("MAX_PROFILES_EXCEEDED", "Maximum number of profiles per user is 5.");

        // Check email uniqueness
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var existingEmailProfile = (await _unitOfWork.ProfileRepository.FindAsync(p => p.Email == request.Email, cancellationToken)).FirstOrDefault();
            if (existingEmailProfile != null)
                return ApiResponse<CreateProfileResponseDto>.Failure("EMAIL_ALREADY_USED", "This email is already used by another profile.");
        }

        // Set IsPrimary for first profile
        bool isPrimary = !profiles.Any();
        var profile = new Portal.Domain.Entities.Profile(request.UserId, request.Name, request.ProfileTypeId, request.AvatarUrl, request.IsLocked, request.Email);
        if (isPrimary) profile.SetPrimary(true);

        await _unitOfWork.ProfileRepository.AddAsync(profile, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CreateProfileResponseDto
        {
            ProfileId = profile.Id,
            Name = profile.Name,
            ProfileTypeId = profile.ProfileTypeId,
            AvatarUrl = profile.AvatarUrl,
            IsActive = profile.IsActive,
            IsLocked = profile.IsLocked,
            Email = profile.Email
        };
        return ApiResponse<CreateProfileResponseDto>.Success(response);
    }
}
