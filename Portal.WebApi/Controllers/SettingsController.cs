using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.Settings;
using Portal.Shared.DTOs;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous] // Make settings endpoints publicly accessible
    public class SettingsController : ControllerBase
    {
      private readonly IMediator _mediator;

        public SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

  [HttpGet("admin")]
        public async Task<IActionResult> GetAdminSettings(CancellationToken cancellationToken)
  {
            var settings = await _mediator.Send(new GetAdminSettingsQuery(), cancellationToken);
   return Ok(settings);
        }

  [HttpGet("profile/{profileId}")]
        public async Task<IActionResult> GetProfileSettings(Guid profileId, CancellationToken cancellationToken)
        {
            var settings = await _mediator.Send(new GetProfileSettingsQuery { ProfileId = profileId }, cancellationToken);
    return Ok(settings);
        }
    }
}
