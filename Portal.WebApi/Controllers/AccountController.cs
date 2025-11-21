using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.Account;
using Portal.Application.Queries.Account;
using Portal.API.Extensions;


namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;

        public AccountController(IMediator mediator, ILogger<AuthController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Authorize]
        [HttpGet("account-overview")]
        [ProducesResponseType(typeof(ApiResponse<AccountOverviewResponseDto>), 200)]
        public async Task<IActionResult> GetAccountOverview()
        {
            var userId = User.GetUserIdOrThrow();   // from JWT
            //Guid.TryParse(userIdClaim, out var userId);

            var result = await _mediator.Send(new GetAccountOverviewQuery(userId));

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
