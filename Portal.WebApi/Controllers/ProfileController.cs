using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.UseCases.Profile.GetUserProfiles;
using Portal.Application.UseCases.Profile.SelectProfile;
using Portal.Application.UseCases.Profile.VerifyProfileOtp;
using Portal.Application.UseCases.Profile.CreateProfile;
using Portal.Application.DTOs.Profile;
using Portal.API.Extensions;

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
}
