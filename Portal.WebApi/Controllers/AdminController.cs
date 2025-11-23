using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Commands.Admin;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;

        public AdminController( IMediator _mediater, IUnitOfWork _unitOfWork )
        {
            mediator = _mediater;
            unitOfWork = _unitOfWork;
            
        }

        [HttpGet("currencies")]
        public async Task<IActionResult> GetAllCurrucies()
        {
            var result = await mediator.Send(new CurrncyQueryRequst());

            if (result.IsSuccess)
                return Ok(result);

            if (result.HasValidationErrors)
                return BadRequest(result);

            return StatusCode(500, result);
        }

        [HttpGet("languages")]
        public async Task<IActionResult> GetLanguages()
        {
            var result = await mediator.Send(new LangagesRequsrQuery());

            if (result.IsSuccess)
                return Ok(result);

            if (result.HasValidationErrors)
                return BadRequest(result);

            return StatusCode(500, result);
        }
        [HttpGet("paymentways")]
        public async Task<IActionResult> GetPaymentWays()
        {
            var result = await mediator.Send(new PaymentWayQueryRequst());

            if (result.IsSuccess)
                return Ok(result);

            if (result.HasValidationErrors)
                return BadRequest(result);

            return StatusCode(500, result);
        }

        // Update settings - frontend sends the lookup IDs from user selections
        [HttpPost("adminsettings")]
        public async Task<IActionResult> UpdateSettings([FromBody] AdminsettingComand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        // Get current settings
        [HttpGet("getadminsettings")]
        public async Task<IActionResult> GetSettings(CancellationToken cancellationToken)
        {
            var settings = await unitOfWork.AdminSettingsRepository.GetAllAsync(cancellationToken);
            var setting = settings.FirstOrDefault();

            if (setting == null)
                return NotFound("Admin settings not configured");

            var dto = new AdminSettingsResponseDTO
            {
                LangId = setting.LangId,
                CurrId = setting.CurrId,
                PaymentwayId = setting.PaymentwayId,
                PlatFormNAme = setting.PlatFormNAme,
                SupporEmail = setting.SupporEmail,
                HomePageVedioUrl = setting.HomePageVedioUrl,
                TVShowUrl = setting.TVShowUrl,
                MoviesDefualtPreviewUrl = setting.MoviesDefualtPreviewUrl,
                GamsDefualtPreviewUrl = setting.GamsDefualtPreviewUrl,
                EmailNotifications = setting.EmailNotifications,
                PushNotifications = setting.PushNotifications,
                SmsNotifications = setting.SmsNotifications
            };

            return Ok(ApiResponse<AdminSettingsResponseDTO>.Success(dto));
        }

    }
}
