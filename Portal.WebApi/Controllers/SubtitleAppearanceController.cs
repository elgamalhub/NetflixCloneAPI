using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.DTOs.SubtitleAppearance;
using Portal.Application.UseCases.SubtitleAppearance.UpdateSubtitleAppearance;
using Portal.Application.UseCases.SubtitleAppearance.GetSubtitleAppearance;
using Portal.API.Extensions;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubtitleAppearanceController : ControllerBase
{
 private readonly IMediator _mediator;
 public SubtitleAppearanceController(IMediator mediator)
 {
 _mediator = mediator;
 }

 /// <summary>
 /// Update or insert subtitle appearance for a profile
 /// </summary>
 [HttpPut("update/{profileId}")]
 public async Task<IActionResult> UpdateSubtitleAppearance(Guid profileId, [FromBody] UpdateSubtitleAppearanceDto dto)
 {
 var userId = User.GetUserIdOrThrow();
 var command = new UpdateSubtitleAppearanceCommand
 {
 UserId = userId,
 ProfileId = profileId,
 FontId = dto.FontId,
 TextSizeId = dto.TextSizeId,
 ShadowId = dto.ShadowId,
 BackgroundId = dto.BackgroundId,
 WindowId = dto.WindowId
 };
 var result = await _mediator.Send(command);
 if (!result.IsSuccess)
 return BadRequest(result);
 return Ok(result);
 }

 /// <summary>
 /// Get subtitle appearance for a profile
 /// </summary>
 [HttpGet("{profileId}")]
 public async Task<IActionResult> GetSubtitleAppearance(Guid profileId)
 {
 var userId = User.GetUserIdOrThrow();
 var query = new GetSubtitleAppearanceQuery { UserId = userId, ProfileId = profileId };
 var result = await _mediator.Send(query);
 if (!result.IsSuccess)
 return BadRequest(result);
 return Ok(result);
 }
}
