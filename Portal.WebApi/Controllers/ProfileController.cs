using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal.API.Extensions;
using Portal.Application.Commands.Profile.CopyProfile;
using Portal.Application.Commands.Profile.TransferProfile;
using Portal.Application.DTOs.Profile;
using Portal.Application.UseCases.Profile.CreateProfile;
using Portal.Application.UseCases.Profile.GetUserProfiles;
using Portal.Application.UseCases.Profile.SelectProfile;
using Portal.Application.UseCases.Profile.TransferProfile;
using Portal.Application.UseCases.Profile.VerifyProfileOtp;
using Portal.Shared.DTOs;
using Portal.Application.UseCases.Profile.TransferProfile;
using Portal.Application.Commands.Profile.TransferProfile;
using Portal.Application.UseCases.Profile.UpdateProfile;
using Portal.Application.UseCases.Profile.LockProfile;
using Portal.Application.UseCases.Profile.UpdateLanguages;
using Portal.Application.UseCases.Profile.GetProfileById;
using Portal.Application.UseCases.Profile.DeleteProfile;
using Portal.Application.UseCases.Profile.TransferProfileToExistingAccount;
using Portal.Application.UseCases.Profile.LogProfileActivity;
using Portal.Application.UseCases.Profile.GetProfileActivity;
using Portal.Infrastructure.Data;
using Portal.Infrastructure.Persistence;
using Portal.Domain.Entities;
using Portal.Application.UseCases.Profile.ParentControl.CreateParentControl;
using Portal.Application.UseCases.Profile.ParentControl.GetParentControl;
using Portal.Application.UseCases.Profile.ParentControl.UpdateParentControl;
using Portal.Application.UseCases.Profile.ParentControl.DeleteParentControl;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProfileController> _logger;
    private readonly AppDbContext _dbContext;

    public ProfileController(IMediator mediator, ILogger<ProfileController> logger, AppDbContext dbContext)
    {
        _mediator = mediator;
        _logger = logger;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Get all profiles for the authenticated user
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProfiles()
    {
        var userId = User.GetUserIdOrThrow();
        var query = new GetUserProfilesQuery { UserId = userId };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Select a profile and get a new token with profile information
    /// If profile is locked, sends OTP to email and requires OTP to unlock
    /// </summary>
    [HttpPost("select/{profileId}")]
    public async Task<IActionResult> SelectProfile(Guid profileId, [FromBody] SelectProfileCommand? body)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new SelectProfileCommand
        {
            UserId = userId,
            ProfileId = profileId,
            OtpCode = body?.OtpCode // Pass OTP if provided
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Verify OTP for locked profile (single responsibility)
    /// </summary>
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyProfileOtp([FromBody] VerifyProfileOtpDto dto)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new VerifyProfileOtpCommand
        {
            UserId = userId,
            ProfileId = dto.ProfileId,
            OtpCode = dto.OtpCode
        };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Create a new profile for the authenticated user
    /// </summary>
    [HttpPost("create-profile")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateProfileCommand body)
    {
        var userId = User.GetUserIdOrThrow();
        body.UserId = userId;
        var result = await _mediator.Send(body);
        return Ok(result);
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> TransferProfile([FromBody] TransferProfileRequest request)
    {
        if (request == null)
            return BadRequest(ApiResponse<TransferProfileResponse>.Failure("INVALID_INPUT", "Request body is required."));

        var command = new TransferProfileCommand
        {
            Email = request.Email,
            ProfileId = request.ProfileId
        };

        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return Ok(result);

        // Map specific error codes to HTTP status codes
        var code = result.Error?.Code ?? string.Empty;

        if (code == "ACCOUNT_NOT_FOUND" || code == "PROFILE_NOT_FOUND")
            return NotFound(result);

        if (code == "PROFILE_ALREADY_OWNED")
            return BadRequest(result);

        // Fallback
        return BadRequest(result);
    }

    /// <summary>
    /// Transfer a profile to an existing account by email and password
    /// </summary>
    [HttpPost("transfer-profile-existing-account")]
    public async Task<IActionResult> TransferProfileToExistingAccount([FromBody] TransferProfileToExistingAccountDto dto)
    {
        var userId = User.GetUserIdOrThrow(); // The user initiating the transfer
        var command = new TransferProfileToExistingAccountCommand
        {
            SourceUserId = userId,
            TargetEmail = dto.Email,
            TargetPassword = dto.Password,
            ProfileId = dto.ProfileId
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Update profile name, email, and game handler
    /// </summary>
    [HttpPut("update-profile/{profileId}")]
    public async Task<IActionResult> UpdateProfile(Guid profileId, [FromBody] UpdateProfileDto dto)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new UpdateProfileCommand
        {
            UserId = userId,
            ProfileId = profileId,
            Name = dto.Name,
            Email = dto.Email,
            GameHandler = dto.GameHandler
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Lock or unlock a profile and set PIN code
    /// </summary>
    [HttpPut("lock-profile/{profileId}")]
    public async Task<IActionResult> LockProfile(Guid profileId, [FromBody] LockProfileDto dto)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new LockProfileCommand
        {
            UserId = userId,
            ProfileId = profileId,
            IsLocked = dto.IsLocked,
            PinCode = dto.PinCode
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<object>.Failure(result.Error?.Code ?? "LOCK_FAILED", result.Error?.Message ?? "Failed to lock profile"));
        // Fetch updated profile to return IsLocked and PinCode
        var query = new GetProfileByIdQuery { UserId = userId, ProfileId = profileId };
        var profileResult = await _mediator.Send(query);
        if (!profileResult.IsSuccess)
            return BadRequest(ApiResponse<object>.Failure(profileResult.Error?.Code ?? "PROFILE_NOT_FOUND", profileResult.Error?.Message ?? "Profile not found"));
        var profile = profileResult.Value;
        return Ok(ApiResponse<object>.Success(new {
            IsLocked = profile?.IsLocked,
            PinCode = profile?.PinCode
        }));
    }

    /// <summary>
    /// Update display and audio language for a profile
    /// </summary>
    [HttpPut("update-languages/{profileId}")]
    public async Task<IActionResult> UpdateLanguages(Guid profileId, [FromBody] UpdateLanguagesDto dto)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new UpdateLanguagesCommand
        {
            UserId = userId,
            ProfileId = profileId,
            DisplayLanguage = dto.DisplayLanguage,
            AudioLanguage = dto.AudioLanguage
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Get all details for a profile by profileId (only if owned by authenticated user)
    /// </summary>
    [HttpGet("GetProfileById/{profileId}")]
    public async Task<IActionResult> GetProfileById(Guid profileId)
    {
        var userId = User.GetUserIdOrThrow();
        var query = new GetProfileByIdQuery { UserId = userId, ProfileId = profileId };
        var result = await _mediator.Send(query);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<object>.Failure(result.Error?.Code ?? "PROFILE_NOT_FOUND", result.Error?.Message ?? "Profile not found"));
        var profile = result.Value;
        return Ok(ApiResponse<object>.Success(new {
            profile.Id,
            profile.Name,
            profile.ProfileTypeId,
            profile.AvatarUrl,
            profile.IsActive,
            profile.IsLocked,
            profile.Email,
            profile.GameHandler,
            profile.DisplayLanguage,
            profile.AudioLanguage,
            profile.IsPrimary,
            profile.CreatedAt,
            profile.ModifiedAt,
            profile.PinCode
        }));
    }

    /// <summary>
    /// Delete a profile by profileId (only if owned by authenticated user)
    /// </summary>
    [HttpDelete("delete-profile/{profileId}")]
    public async Task<IActionResult> DeleteProfile(Guid profileId)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new DeleteProfileCommand { UserId = userId, ProfileId = profileId };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Get display and audio language for a profile by profileId (only if owned by authenticated user)
    /// </summary>
    [HttpGet("get-languages/{profileId}")]
    public async Task<IActionResult> GetLanguages(Guid profileId)
    {
        var userId = User.GetUserIdOrThrow();
        var query = new GetProfileByIdQuery { UserId = userId, ProfileId = profileId };
        var result = await _mediator.Send(query);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<object>.Failure(result.Error?.Code ?? "PROFILE_NOT_FOUND", result.Error?.Message ?? "Profile not found"));
        var profile = result.Value;
        return Ok(ApiResponse<object>.Success(new {
            DisplayLanguage = profile?.DisplayLanguage,
            AudioLanguage = profile?.AudioLanguage
        }));
    }

    /// <summary>
    /// Log profile activity (content view)
    /// </summary>
    [HttpPost("log-activity")]
    public async Task<IActionResult> LogActivity([FromBody] LogProfileActivityDto dto)
    {
        var userId = User.GetUserIdOrThrow();
        var command = new LogProfileActivityCommand
        {
            UserId = userId,
            ProfileId = dto.ProfileId,
            ContentId = dto.ContentId
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Get profile activity (content views)
    /// </summary>
    [HttpGet("activity/{profileId}")]
    public async Task<IActionResult> GetProfileActivity(Guid profileId)
    {
        var userId = User.GetUserIdOrThrow();
        var query = new GetProfileActivityQuery
        {
            UserId = userId,
            ProfileId = profileId
        };
        var result = await _mediator.Send(query);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }
    [HttpPost("copy")]
    public async Task<IActionResult> CopyProfile([FromBody] CopyProfileRequestDto dto, CancellationToken cancellationToken)
    {
        if (dto == null)
            return BadRequest(ApiResponse<CopyProfileResponseDto>.Failure("INVALID_INPUT", "Request body is required."));

        if (dto.ProfileId == Guid.Empty || string.IsNullOrWhiteSpace(dto.AccountEmail))
            return BadRequest(ApiResponse<CopyProfileResponseDto>.Failure("INVALID_INPUT", "ProfileId and AccountEmail are required."));

        try
        {
            var command = new CopyProfileCommand
            {
                ProfileId = dto.ProfileId,
                AccountEmail = dto.AccountEmail
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
                return Ok(result);

            var code = result.Error?.Code ?? string.Empty;

            if (code == "PROFILE_NOT_FOUND" || code == "ACCOUNT_NOT_FOUND")
                return NotFound(result);

            if (code == "PROFILE_ALREADY_OWNED" || code == "INVALID_INPUT")
                return BadRequest(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error copying profile {ProfileId} to {Email}", dto.ProfileId, dto.AccountEmail);
            return StatusCode(500, ApiResponse<CopyProfileResponseDto>.Failure("SERVER_ERROR", "An error occurred while copying the profile."));
        }

        /// <summary>
        /// Verify PIN code for locked profile
        /// </summary>
    }
    [HttpPost("verify-pin")]
    public async Task<IActionResult> VerifyProfilePin([FromBody] VerifyProfilePinDto dto)
    {
        var command = new Portal.Application.UseCases.Profile.VerifyProfilePin.VerifyProfilePinCommand
        {
            ProfileId = dto.ProfileId,
            PinCode = dto.PinCode
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("parent-control")]
    public async Task<IActionResult> CreateParentControl([FromBody] ProfileParentControlDto dto)
    {
        var command = new CreateParentControlCommand
        {
            ProfileId = dto.ProfileId,
            ChosenProfileId = dto.ChosenProfileId,
            AgeRate = dto.AgeRate,
            Restriction = dto.Restriction
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("parent-control")]
    public async Task<IActionResult> UpdateParentControl([FromBody] ProfileParentControlDto dto)
    {
        var command = new UpdateParentControlCommand
        {
            ProfileId = dto.ProfileId,
            ChosenProfileId = dto.ChosenProfileId,
            AgeRate = dto.AgeRate,
            Restriction = dto.Restriction
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("parent-control/{chosenProfileId}")]
    public async Task<IActionResult> DeleteParentControl(Guid chosenProfileId)
    {
        var command = new DeleteParentControlCommand
        {
            ChosenProfileId = chosenProfileId
        };
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("parent-control/{chosenProfileId}")]
    public async Task<IActionResult> GetParentControl(Guid chosenProfileId)
    {
        
        var query = new GetParentControlQuery
        {
            ChosenProfileId = chosenProfileId
        };
        var result = await _mediator.Send(query);
        if (!result.IsSuccess)
            return NotFound(result);
        return Ok(result);
    }
}
