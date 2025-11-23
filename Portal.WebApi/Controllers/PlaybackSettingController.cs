using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Extensions;
using Portal.Application.DTOs.PlaybackSetting;
using Portal.Application.UseCases.PlaybackSetting.UpdatePlaybackSetting;
using Portal.Application.UseCases.PlaybackSetting.GetPlaybackSetting;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlaybackSettingController : ControllerBase
{
 private readonly IMediator _mediator;
 public PlaybackSettingController(IMediator mediator)
 {
 _mediator = mediator;
 }

 /// <summary>
 /// Update or insert playback setting for a profile
 /// </summary>
 [HttpPut("update/{profileId}")]
 public async Task<IActionResult> UpdatePlaybackSetting(Guid profileId, [FromBody] UpdatePlaybackSettingDto dto)
 {
 var userId = User.GetUserIdOrThrow();
 var command = new UpdatePlaybackSettingCommand
 {
 UserId = userId,
 ProfileId = profileId,
 AutoPlayNextEpisode = dto.AutoPlayNextEpisode,
 AutoPlayPreviews = dto.AutoPlayPreviews,
 DataUsageId = dto.DataUsageId
 };
 var result = await _mediator.Send(command);
 if (!result.IsSuccess)
 return BadRequest(result);
 return Ok(result);
 }

 /// <summary>
 /// Get playback setting for a profile
 /// </summary>
 [HttpGet("{profileId}")]
 public async Task<IActionResult> GetPlaybackSetting(Guid profileId)
 {
 var userId = User.GetUserIdOrThrow();
 var query = new GetPlaybackSettingQuery { UserId = userId, ProfileId = profileId };
 var result = await _mediator.Send(query);
 if (!result.IsSuccess)
 return BadRequest(result);
 return Ok(result);
 }
}
