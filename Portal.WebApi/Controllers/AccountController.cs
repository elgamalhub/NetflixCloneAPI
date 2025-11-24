using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Extensions;
using Portal.Application.Commands.Account.UpdatePlan;
using Portal.Application.DTOs.Account;
using Portal.Application.DTOs.Auth;
using Portal.Application.Features.Auth.Commands.UpdatePassword;
using Portal.Application.Queries.Account;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Shared.DTOs;
using Portal.Application.UseCases.Payment;
using Portal.Application.UseCases.Payment.GetPaymentTypes;
using Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans;
using Portal.Application.DTOs.Profile;
using Portal.Application.UseCases.AccessDevice;
using Portal.Application.UseCases.MobileDownloadDevice;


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

        /// <summary>
        /// Update password using a token (token typically comes from header "Authorization: Bearer ...").
        /// Request body contains NewPassword and optionally Token. Header token takes precedence.
        /// POST /api/account/update-password
        /// </summary>
        [Authorize]
        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null)
                return BadRequest(ApiResponse<UpdatePasswordResponseDto>.Failure("INVALID_INPUT", "Request body is required."));

            var userId = User.GetUserIdOrThrow();

            var command = new UpdatePasswordCommand(userId, dto.CurrentPassword, dto.NewPassword);
            var result = await _mediator.Send(command, cancellationToken);

            if (result.HasValidationErrors)
                return BadRequest(result);

            if (!result.IsSuccess)
            {
                var code = result.Error?.Code ?? string.Empty;
                if (code == "ACCOUNT_NOT_FOUND")
                    return NotFound(result);

                if (code == "INVALID_CURRENT_PASSWORD" || code == "SAME_PASSWORD" || code == "INVALID_INPUT")
                    return BadRequest(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        [Authorize]
        [HttpPut("mobile")]
        public async Task<IActionResult> UpdateMobile([FromBody] UpdateMobileNumberRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.MobileNumber))
                return BadRequest(ApiResponse<UpdateMobileNumberResponseDto>.Failure("INVALID_INPUT", "MobileNumber is required."));
            var userId = User.GetUserIdOrThrow();
            try
            {
                var command = new UpdateMobileNumberCommand(userId,dto.MobileNumber.Trim());
                var result = await _mediator.Send(command, cancellationToken);

                if (result.HasValidationErrors)
                    return BadRequest(result);

                if (!result.IsSuccess)
                {
                    var code = result.Error?.Code ?? string.Empty;
                    if (code == "ACCOUNT_NOT_FOUND")
                        return NotFound(result);
                    if (code == "MOBILE_ALREADY_IN_USE" || code == "INVALID_MOBILE_FORMAT" || code == "INVALID_INPUT")
                        return BadRequest(result);
                    if (code == "UNAUTHORIZED")
                        return Unauthorized(result);

                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Local controller logging (AuthController has _logger)
                _logger.LogError(ex, "Unhandled error in UpdateMobile");
                return StatusCode(500, ApiResponse<UpdateMobileNumberResponseDto>.Failure("SERVER_ERROR", "An error occurred while updating mobile number."));
            }
        }

        [HttpPut("update-plan")]
        [Authorize] // Add JWT authentication
        [ProducesResponseType(typeof(ApiResponse<UpdatePlanResponseDto>), 200)]
        public async Task<IActionResult> ChoosePlan(
       [FromBody] UpdatePlanRequestDto request,
       CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

            var command = new UpdatePlanCommand
            {
                UserId = userId.Value,
                SubscriptionPlanId = request.SubscriptionPlanId
            };

            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpGet("payment-history")]
        [ProducesResponseType(typeof(ApiResponse<List<PaymentHistorySimpleDto>>),200)]
        public async Task<IActionResult> GetPaymentHistory(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var result = await _mediator.Send(new Portal.Application.UseCases.Payment.GetPaymentHistory.GetPaymentHistoryQuery { UserId = userId }, cancellationToken);
            if (!result.IsSuccess || result.Value == null)
                return BadRequest(result);

            // Map to simplified DTO
            var mapped = result.Value.Select(p => new PaymentHistorySimpleDto
            {
                Date = p.CreatedAt,
                Description = p.PlanName ?? p.PaymentType,
                PaymentMethod = p.PaymentType == "Card" && !string.IsNullOrEmpty(p.TransactionId)
                    ? p.TransactionId
                    : p.PaymentType,
                TotalPaid = p.TotalPrice
            }).ToList();

            return Ok(ApiResponse<List<PaymentHistorySimpleDto>>.Success(mapped));
        }

        [Authorize]
        [HttpPost("redeem-promocode")]
        public async Task<IActionResult> RedeemPromoCode([FromBody] RedeemPromoCodeRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.PromoCode))
                return BadRequest(ApiResponse<object>.Failure("INVALID_INPUT", "Promo code is required."));
            var userId = User.GetUserIdOrThrow();
            var command = new RedeemPromoCodeCommand { UserId = userId, PromoCode = dto.PromoCode.Trim() };
            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpGet("payment-types")]
        [ProducesResponseType(typeof(ApiResponse<List<PaymentTypeDto>>),200)]
        public async Task<IActionResult> GetPaymentTypes(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new Portal.Application.UseCases.Payment.GetPaymentTypes.GetPaymentTypesQuery(), cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpPost("change-payment-method")]
        public async Task<IActionResult> ChangePaymentMethod([FromBody] ChangePaymentMethodRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null || dto.PaymentTypeId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Failure("INVALID_INPUT", "PaymentTypeId is required."));
            var userId = User.GetUserIdOrThrow();
            var user = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByIdQuery(userId));
            if (user == null)
                return NotFound(ApiResponse<object>.Failure("USER_NOT_FOUND", "User not found."));
            user.PaymentTypeId = dto.PaymentTypeId;
            await _mediator.Send(new Portal.Application.Commands.Account.UpdateUserCommand(user));
            return Ok(ApiResponse<object>.Success(new { Message = "Payment method updated successfully." }));
        }

        [Authorize]
        [HttpGet("user-payment-type")]
        [ProducesResponseType(typeof(ApiResponse<PaymentTypeDto>),200)]
        public async Task<IActionResult> GetUserPaymentType(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var user = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByIdQuery(userId));
            if (user == null || user.PaymentTypeId == null)
                return NotFound(ApiResponse<object>.Failure("NOT_FOUND", "User or payment type not found."));
            var paymentType = await _mediator.Send(new Portal.Application.UseCases.Payment.GetPaymentTypes.GetPaymentTypesQuery());
            var type = paymentType.Value?.FirstOrDefault(pt => pt.Id == user.PaymentTypeId);
            if (type == null)
                return NotFound(ApiResponse<object>.Failure("NOT_FOUND", "Payment type not found."));
            return Ok(ApiResponse<PaymentTypeDto>.Success(type));
        }

        [Authorize]
        [HttpGet("user-plan-type")]
        public async Task<IActionResult> GetUserPlanType(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var user = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByIdQuery(userId));
            if (user == null || user.CurrentSubscriptionPlanId == null)
                return NotFound(ApiResponse<object>.Failure("NOT_FOUND", "User or plan not found."));
            var plan = await _mediator.Send(new Portal.Application.Queries.Account.GetSubscriptionPlanByIdQuery(user.CurrentSubscriptionPlanId.Value));
            if (plan == null)
                return NotFound(ApiResponse<object>.Failure("NOT_FOUND", "Plan not found."));
            return Ok(ApiResponse<object>.Success(plan));
        }

        [Authorize]
        [HttpGet("all-user-info")]
        [ProducesResponseType(typeof(ApiResponse<AllUserInfoResponseDto>),200)]
        public async Task<IActionResult> GetAllUserInfo(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            // Get user entity
            var user = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByIdQuery(userId));
            if (user == null)
                return NotFound(ApiResponse<object>.Failure("USER_NOT_FOUND", "User not found."));

            // Get current plan
            SubscriptionPlanDto? currentPlan = null;
            if (user.CurrentSubscriptionPlanId != null)
            {
                var planEntity = await _mediator.Send(new Portal.Application.Queries.Account.GetSubscriptionPlanByIdQuery(user.CurrentSubscriptionPlanId.Value));
                if (planEntity != null)
                {
                    currentPlan = new SubscriptionPlanDto
                    {
                        Id = planEntity.Id,
                        Name = planEntity.Name,
                        DisplayName = planEntity.DisplayName,
                        Description = planEntity.DescriptionEn,
                        MonthlyPrice = planEntity.MonthlyPrice,
                        Currency = planEntity.Currency,
                        Resolution = planEntity.Resolution,
                        VideoQuality = planEntity.VideoQuality,
                        HasHDR = planEntity.HasHDR,
                        HasSpatialAudio = planEntity.HasSpatialAudio,
                        MaxConcurrentStreams = planEntity.MaxConcurrentStreams,
                        MaxDownloadDevices = planEntity.MaxDownloadDevices,
                        IsPopular = false // Not available in entity
                    };
                }
            }

            // Get current payment method
            PaymentTypeDto? currentPaymentMethod = null;
            if (user.PaymentTypeId != null)
            {
                var paymentTypesResult = await _mediator.Send(new Portal.Application.UseCases.Payment.GetPaymentTypes.GetPaymentTypesQuery(), cancellationToken);
                currentPaymentMethod = paymentTypesResult.Value?.FirstOrDefault(pt => pt.Id == user.PaymentTypeId);
            }

            // Get profiles list
            var profilesResult = await _mediator.Send(new Portal.Application.UseCases.Profile.GetUserProfiles.GetUserProfilesQuery { UserId = userId }, cancellationToken);
            var profiles = profilesResult?.Value?.Profiles ?? new List<ProfileDto>();

            var response = new AllUserInfoResponseDto
            {
                Email = user.Email,
                PhoneNumber = user.phoneNumber,
                CurrentPlan = currentPlan,
                CurrentPaymentMethod = currentPaymentMethod,
                Profiles = profiles
            };
            return Ok(ApiResponse<AllUserInfoResponseDto>.Success(response));
        }

        [Authorize]
        [HttpPut("update-email")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(ApiResponse<object>.Failure("INVALID_INPUT", "Email is required."));

            var newEmail = dto.Email.Trim().ToLowerInvariant();
            var userId = User.GetUserIdOrThrow();

            // Check if email already exists
            var existingUser = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByEmailQuery(newEmail));
            if (existingUser != null)
                return BadRequest(ApiResponse<object>.Failure("EMAIL_EXISTS", "Email is already registered."));

            // Get current user
            var user = await _mediator.Send(new Portal.Application.Queries.Account.GetUserByIdQuery(userId));
            if (user == null)
                return NotFound(ApiResponse<object>.Failure("USER_NOT_FOUND", "User not found."));

            user.UpdateEmail(newEmail);
            await _mediator.Send(new Portal.Application.Commands.Account.UpdateUserCommand(user));

            return Ok(ApiResponse<object>.Success(new { Message = "Email updated successfully." }));
        }

        [Authorize]
        [HttpGet("access-devices")]
        public async Task<IActionResult> GetAccessDevices(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var devices = await _mediator.Send(new GetAccessDevicesQuery { UserId = userId }, cancellationToken);
            return Ok(ApiResponse<List<AccessDeviceDto>>.Success(devices));
        }

        [Authorize]
        [HttpPost("access-devices")]
        public async Task<IActionResult> SaveAccessDevice([FromBody] SaveAccessDeviceRequestDto dto, CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var result = await _mediator.Send(new SaveAccessDeviceCommand { UserId = userId, Dto = dto }, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpPost("signout-all-device")]
        public async Task<IActionResult> SignOutAllDevice(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var result = await _mediator.Send(new SignOutAllDeviceCommand { UserId = userId }, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpPost("sign-out-device")]
        public async Task<IActionResult> SignOutDevice([FromBody] SignOutDeviceRequestDto dto, CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var result = await _mediator.Send(new SignOutDeviceCommand { UserId = userId, DeviceId = dto.DeviceId }, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize]
        [HttpPost("add-mobile-device")]
        public async Task<IActionResult> AddMobileDevice([FromBody] AddMobileDeviceRequestDto dto, CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(ApiResponse<object>.Failure("INVALID_INPUT", "Device name is required."));
            var userId = User.GetUserIdOrThrow();
            var deviceId = await _mediator.Send(new AddMobileDeviceCommand { UserId = userId, Name = dto.Name }, cancellationToken);
            return Ok(ApiResponse<object>.Success(new { DeviceId = deviceId }));
        }

        [Authorize]
        [HttpGet("mobile-devices")]
        public async Task<IActionResult> GetMobileDevices(CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var devices = await _mediator.Send(new GetMobileDevicesQuery { UserId = userId }, cancellationToken);
            return Ok(ApiResponse<List<MobileDownloadDeviceDto>>.Success(devices));
        }

        [Authorize]
        [HttpDelete("remove-mobile-device/{deviceId}")]
        public async Task<IActionResult> RemoveMobileDevice(Guid deviceId, CancellationToken cancellationToken)
        {
            var userId = User.GetUserIdOrThrow();
            var result = await _mediator.Send(new RemoveMobileDeviceCommand { UserId = userId, DeviceId = deviceId }, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
