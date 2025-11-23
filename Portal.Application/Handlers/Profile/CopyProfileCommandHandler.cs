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
            _logger.LogWarning("CopyProfileCommand received with empty AccountEmail");
            return ApiResponse<CopyProfileResponseDto>.Failure("INVALID_INPUT", "AccountEmail is required.");
        }

        try
        {
            // Load source profile
            var profile = await _unitOfWork.ProfileRepository
                .GetByIdAsync(request.ProfileId, cancellationToken);

            if (profile == null)
            {
                _logger.LogWarning("Source profile not found: {ProfileId}", request.ProfileId);
                return ApiResponse<CopyProfileResponseDto>.Failure("PROFILE_NOT_FOUND", "Profile not found.");
            }

            // Load target account
            var targetEmail = request.AccountEmail.Trim();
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

            // Validate profile count limit (max 5)
            var existingProfileCount = await _unitOfWork.ProfileRepository
                .GetUserProfileCountAsync(targetAccount.Id, cancellationToken);

            if (existingProfileCount >= 5)
            {
                _logger.LogInformation("Copy aborted: target account {Email} already has {Count} profiles (limit reached)", targetEmail, existingProfileCount);
                return ApiResponse<CopyProfileResponseDto>.Failure("MAX_PROFILES_REACHED", "Target account already has the maximum number of profiles (5).");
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

            // Fetch saved contents for source profile (many-to-many ProfileSavedContent)
            var savedContents = await _unitOfWork.ProfileSavedContentRepository
                .FindAsync(sc => sc.ProfileId == profile.Id, cancellationToken);

            // Add new profile (tracked by EF)
            await _unitOfWork.ProfileRepository.AddAsync(newProfile, cancellationToken);

            if (savedContents != null)
            {
                foreach (var sc in savedContents)
                {
                    // Skip if target already has the same ProfileId+ContentId pair to avoid unique index violation
                    var existing = await _unitOfWork.ProfileSavedContentRepository
                        .FirstOrDefaultAsync(psc => psc.ProfileId == newProfile.Id && psc.ContentId == sc.ContentId, cancellationToken);

                    if (existing != null)
                    {
                        _logger.LogInformation("Skipping saved content copy for content {ContentId} because target profile {ProfileId} already has it", sc.ContentId, newProfile.Id);
                        continue;
                    }

                    // Prefer using domain constructor if available: ProfileSavedContent(Guid profileId, Guid contentId, int displayOrder)
                    var pscType = sc.GetType();
                    var ctor = pscType.GetConstructor(new Type[] { typeof(Guid), typeof(Guid), typeof(int) });

                    if (ctor != null)
                    {
                        // attempt to read display order, fallback to 0
                        var displayOrderProp = pscType.GetProperty("DisplayOrder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        var displayOrder = 0;
                        if (displayOrderProp != null)
                        {
                            var val = displayOrderProp.GetValue(sc);
                            if (val is int i) displayOrder = i;
                        }

                        var newSaved = (ProfileSavedContent?)ctor.Invoke(new object[] { newProfile.Id, sc.ContentId, displayOrder });
                        if (newSaved != null)
                        {
                            await _unitOfWork.ProfileSavedContentRepository.AddAsync(newSaved, cancellationToken);
                            continue;
                        }
                    }

                    // Fallback: create instance and copy properties (exclude Id)
                    var newSavedFallback = (ProfileSavedContent?)Activator.CreateInstance(pscType, true);
                    if (newSavedFallback == null)
                    {
                        _logger.LogWarning("Unable to create instance of ProfileSavedContent for cloning. Skipping content id {ContentId}", sc.ContentId);
                        continue;
                    }

                    // Copy public writable properties except Id and ProfileId
                    foreach (var prop in pscType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                    {
                        if (!prop.CanWrite) continue;
                        if (string.Equals(prop.Name, "Id", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop.Name, "ProfileId", StringComparison.OrdinalIgnoreCase)) continue;

                        var value = prop.GetValue(sc);
                        prop.SetValue(newSavedFallback, value);
                    }

                    // Set ProfileId to newProfile.Id (property or backing field)
                    var profileIdProp = pscType.GetProperty("ProfileId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (profileIdProp != null && profileIdProp.CanWrite)
                    {
                        profileIdProp.SetValue(newSavedFallback, newProfile.Id);
                    }
                    else
                    {
                        var backingField = pscType.GetField("<ProfileId>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
                        if (backingField != null)
                            backingField.SetValue(newSavedFallback, newProfile.Id);
                    }

                    // If ContentId property isn't set by above, set it explicitly
                    var contentIdProp = pscType.GetProperty("ContentId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (contentIdProp != null && contentIdProp.CanWrite)
                        contentIdProp.SetValue(newSavedFallback, sc.ContentId);

                    await _unitOfWork.ProfileSavedContentRepository.AddAsync(newSavedFallback, cancellationToken);
                }
            }

            // Persist everything in one save
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Profile {ProfileId} copied to account {TargetAccountId} as new profile {NewProfileId} with saved contents count {Count}",
                profile.Id, targetAccount.Id, newProfile.Id, savedContents is null ? 0 : (int?)(await GetCountAsync(savedContents, cancellationToken)) ?? 0);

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

    private static async Task<int> GetCountAsync<T>(IEnumerable<T> items, CancellationToken cancellationToken)
    {
        // simple helper to avoid LINQ.Count() polluting using list - kept async signature for potential future DB ops
        await Task.CompletedTask;
        return items is ICollection<T> c ? c.Count : System.Linq.Enumerable.Count(items);
    }
}