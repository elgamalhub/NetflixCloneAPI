using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.Commands.Profile.CopyProfile;
using Portal.Application.DTOs.Profile;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;



public class CopyProfileCommandHandler : IRequestHandler<CopyProfileCommand, ApiResponse<CopyProfileResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CopyProfileCommandHandler> _logger;

    public CopyProfileCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<CopyProfileCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<CopyProfileResponseDto>> Handle(CopyProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.ProfileId == Guid.Empty)
        {
            _logger.LogWarning("CopyProfileCommand received with empty ProfileId");
            return ApiResponse<CopyProfileResponseDto>.Failure("INVALID_INPUT", "ProfileId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.AccountEmail))
        {
            _logger.LogWarning("CopyProfileCommand received with empty TargetAccountEmail");
            return ApiResponse<CopyProfileResponseDto>.Failure("INVALID_INPUT", "TargetAccountEmail is required.");
        }

        try
        {
            // Load source profile (include related navigation if needed)
            var profile = await _unitOfWork.ProfileRepository
                .GetByIdAsync(request.ProfileId, cancellationToken);

            if (profile == null)
            {
                _logger.LogWarning("Source profile not found: {ProfileId}", request.ProfileId);
                return ApiResponse<CopyProfileResponseDto>.Failure("PROFILE_NOT_FOUND", "Profile not found.");
            }

            // Load target account
            var targetEmail = request.AccountEmail.Trim().ToLowerInvariant();
            var targetAccount = await _unitOfWork.AccountRepository
                .GetByEmailAsync(targetEmail, cancellationToken);

            if (targetAccount == null)
            {
                _logger.LogWarning("Target account not found for email: {Email}", targetEmail);
                return ApiResponse<CopyProfileResponseDto>.Failure("ACCOUNT_NOT_FOUND", "Target account not found.");
            }

            // Prevent copying into same account
            if (profile.UserId == targetAccount.Id)
            {
                _logger.LogInformation("Copy aborted: profile {ProfileId} already belongs to {Email}", profile.Id, targetEmail);
                return ApiResponse<CopyProfileResponseDto>.Failure("PROFILE_ALREADY_OWNED", "Profile already belongs to the target account.");
            }

            // Create a new Profile instance for the target account using domain ctor
            var newProfile = new Profile(
                userId: targetAccount.Id,
                name: profile.Name,
                profileTypeId: profile.ProfileTypeId,
                avatarUrl: profile.AvatarUrl,
                isLocked: profile.IsLocked,
                email: profile.Email);

            // Copy optional properties if present (Language, AgeRestriction, etc.)
            CopyOptionalPropertyIfExists(profile, newProfile, "Language");
            CopyOptionalPropertyIfExists(profile, newProfile, "AgeRestriction");

            // Do NOT copy watch history or other user activity.

            // Persist
            await _unitOfWork.ProfileRepository.AddAsync(newProfile, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Profile {ProfileId} copied to account {TargetAccountId} as new profile {NewProfileId}",
                profile.Id, targetAccount.Id, newProfile.Id);

            var response = new CopyProfileResponseDto
            {
                NewProfileId = newProfile.Id,
                Message = $"Profile copied to account {targetAccount.Email} as profile {newProfile.Id}."
            };

            return ApiResponse<CopyProfileResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error copying profile {ProfileId} to {Email}", request.ProfileId, request.AccountEmail);
            return ApiResponse<CopyProfileResponseDto>.Failure("SERVER_ERROR", "An error occurred while copying the profile.");
        }
    }

    private static void CopyOptionalPropertyIfExists(object source, object target, string propertyName)
    {
        var srcType = source.GetType();
        var destType = target.GetType();

        var srcProp = srcType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (srcProp == null)
            return;

        var value = srcProp.GetValue(source);

        var destProp = destType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (destProp != null && destProp.CanWrite)
        {
            destProp.SetValue(target, value);
            return;
        }

        var backingField = destType.GetField($"<{propertyName}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
        if (backingField != null)
        {
            backingField.SetValue(target, value);
        }
    }
}