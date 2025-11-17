using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.UseCases.Profile.GetUserProfiles;
using Portal.Application.UseCases.Profile.SelectProfile;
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
 /// </summary>
    [HttpPost("select/{profileId}")]
    public async Task<IActionResult> SelectProfile(Guid profileId)
    {
   var userId = User.GetUserIdOrThrow();
        var command = new SelectProfileCommand
    {
   UserId = userId,
            ProfileId = profileId
        };

    var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
