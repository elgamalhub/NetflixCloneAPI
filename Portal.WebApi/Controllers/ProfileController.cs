using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IMediator mediator, ILogger<ProfileController> logger)
    {
        _mediator = mediator;
        _logger = logger;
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
    }
}
