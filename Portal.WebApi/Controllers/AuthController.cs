using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Extensions;
using Portal.Application.DTOs.Auth;
using Portal.Application.DTOs.Payment;
using Portal.Application.Features.Auth.Commands.LoginWithOTP;
using Portal.Application.Features.Auth.Commands.LoginWithPassword;
using Portal.Application.Features.Auth.Commands.Logout;
using Portal.Application.Features.Auth.Commands.Register;
using Portal.Application.Features.Auth.Commands.RequestRefreshToken;
using Portal.Application.Features.Auth.Commands.ResendActivation;
using Portal.Application.Features.Auth.Commands.RevokeSession;
using Portal.Application.Features.Auth.Commands.SetPassword;
using Portal.Application.Features.Auth.Commands.Tokens.RevokeAllUserTokens;
using Portal.Application.Features.Auth.Commands.VerifyActivation;
using Portal.Application.Features.Auth.Queries;
using Portal.Application.Features.Auth.Queries.CheckEmailStatus;
using Portal.Application.Queries.Auth;
using Portal.Application.UseCases.Auth.Activation.CheckOnboardingStatus;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Application.UseCases.Auth.Activation.ChoosePlanWithActivationToken;
using Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans;
using Portal.Application.UseCases.Payment.AddCard;
using Portal.Application.UseCases.Payment.GetPaymentHistory;
using Portal.Application.UseCases.Payment.GetPaymentTypes;
using Portal.Application.UseCases.Payment.GetUserCards;
using Portal.Application.UseCases.Payment.ProcessPayment;
using Portal.Application.UseCases.Payment.SelectPaymentMethod;
using Portal.Application.UseCases.Payment.ProcessWalletPayment;
using Portal.Application.UseCases.Payment.ProcessCardPayment;
using Portal.Shared.DTOs;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Check email status and determine which step user is at in registration flow
    /// </summary>
    [HttpPost("check-email")]
    [ProducesResponseType(typeof(ApiResponse<EmailStatusResponseDto>), 200)]
    public async Task<IActionResult> CheckEmailStatus(
        [FromBody] CheckEmailStatusDto dto,
        CancellationToken cancellationToken)
    {
        var query = new CheckEmailStatusQuery(dto.Email);
        var result = await _mediator.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Register a new user - sends activation link via email
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), 200)]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto request, CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(request.Email);
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Verify activation token when user clicks email link
    /// </summary>
    [HttpGet("verify-activation")]
    [ProducesResponseType(typeof(ApiResponse<VerifyActivationResponseDto>), 200)]

    public async Task<IActionResult> VerifyActivation([FromQuery] string token)
    {
        var result = await _mediator.Send(new VerifyActivationCommand(token));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Set password and activate account
    /// </summary>
    [HttpPost("set-password")]
    [ProducesResponseType(typeof(ApiResponse<SetPasswordResponseDto>), 200)]
    public async Task<IActionResult> SetPassword(
        [FromBody] SetPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var command = new SetPasswordCommand(dto.Email, dto.Password, dto.ConfirmPassword);
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Resend activation link if expired
    /// </summary>
    [HttpPost("resend-activation")]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), 200)]
    public async Task<IActionResult> ResendActivation(
        [FromBody] ResendActivationCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Step 1: Request password reset - sends reset link via email
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse<ForgotPasswordResponseDto>), 200)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var command = new Portal.Application.Features.Auth.Commands.ForgotPassword.ForgotPasswordCommand(dto.Email);
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Step 2: Verify reset password token
    /// </summary>
    [HttpGet("verify-reset-token")]
    [ProducesResponseType(typeof(ApiResponse<VerifyResetTokenResponseDto>), 200)]
    public async Task<IActionResult> VerifyResetToken([FromQuery] string token, CancellationToken cancellationToken)
    {
        var command = new Portal.Application.Features.Auth.Commands.VerifyResetToken.VerifyResetTokenCommand(token);
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Step 3: Reset password with token
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse<ResetPasswordResponseDto>), 200)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var command = new Portal.Application.Features.Auth.Commands.ResetPassword.ResetPasswordCommand(
            dto.Email,
            dto.Token,
            dto.NewPassword,
            dto.ConfirmPassword);
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    [HttpPost("login/password")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    public async Task<IActionResult> LoginWithPassword(
        [FromBody] LoginWithPasswordDto request,
        CancellationToken cancellationToken)
    {
        // Capture IP and UserAgent from HTTP context
        var command = new LoginWithPasswordCommand( 
            request.Email,
            request.Password,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers["User-Agent"].ToString());

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Step 1: Request OTP - sends OTP code via email
    /// </summary>
    [HttpPost("login/otp/request")]
    [ProducesResponseType(typeof(ApiResponse<string>), 200)]
    public async Task<IActionResult> RequestOTP(
        [FromBody] RequestOtpDto request,
        CancellationToken cancellationToken)
    {
        var command = new RequestOtpCommand(request.Email);

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Step 2: Login with OTP code
    /// </summary>
    [HttpPost("login/otp/verify")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    public async Task<IActionResult> LoginWithOTP(
        [FromBody] LoginWithOtpDto request,
        CancellationToken cancellationToken)
    {
        var command = new LoginWithOtpCommand(
            request.Email,
            request.OtpCode,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers["User-Agent"].ToString());

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<RefreshTokenResponseDto>), 200)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenRequestDto request,
        CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand(
            request.RefreshToken, 
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers["User-Agent"].ToString());

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Logout (invalidate token)
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("logout/all")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId(); // Using extension method
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new RevokeAllUserTokensCommand(userId.Value);
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("sessions")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserSessionsResponseDto>), 200)]
    public async Task<IActionResult> GetUserSessions(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var query = new GetUserSessionsQuery(userId.Value);
        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }


    [HttpDelete("sessions/{sessionId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> RevokeSession(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId(); // Using extension method
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new RevokeSessionCommand
        {
            SessionId = sessionId,
            UserId = userId.Value
        };

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }


    /// <summary>
    /// Get available subscription plans
    /// </summary>
    [HttpGet("plans")]
    [ProducesResponseType(typeof(ApiResponse<GetAvailablePlansResponseDto>), 200)]
    public async Task<IActionResult> GetAvailablePlans(
        CancellationToken cancellationToken)
    {
        var query = new GetAvailablePlansQuery();
        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }


    /// <summary>
    /// Choose subscription plan (completes onboarding)
    /// </summary>
    [HttpPost("activate/choose-plan")]
    [Authorize] // Add JWT authentication
    [ProducesResponseType(typeof(ApiResponse<ChoosePlanResponseDto>), 200)]
    public async Task<IActionResult> ChoosePlan(
        [FromBody] ChoosePlanRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new ChoosePlanCommand
        {
            UserId = userId.Value,
            SubscriptionPlanId = request.SubscriptionPlanId
        };

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Choose subscription plan using activation token (for password-less registration flow)
    /// </summary>
    [HttpPost("activate/choose-plan-with-token")]
    [ProducesResponseType(typeof(ApiResponse<ChoosePlanWithActivationTokenResponseDto>), 200)]
    public async Task<IActionResult> ChoosePlanWithActivationToken(
        [FromBody] ChoosePlanWithActivationTokenRequestDto request,
        CancellationToken cancellationToken)
    {
        var command = new ChoosePlanWithActivationTokenCommand
        {
            ActivationToken = request.ActivationToken,
            SubscriptionPlanId = request.SubscriptionPlanId
        };

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get available payment types (Cash, Card, Wallet)
    /// </summary>
    [HttpGet("payment/types")]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentTypeDto>>), 200)]
    public async Task<IActionResult> GetPaymentTypes(
        CancellationToken cancellationToken)
    {
        var query = new GetPaymentTypesQuery();
        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Process payment for subscription
    /// </summary>
    [HttpPost("payment/process")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), 200)]
    public async Task<IActionResult> ProcessPayment(
        [FromBody] PaymentRequestDto request,
 CancellationToken cancellationToken)
    {
var userId = User.GetUserId();
        if (userId == null)
   return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new ProcessPaymentCommand
        {
UserId = userId.Value,
SubscriptionPlanId = request.SubscriptionPlanId,
            PaymentTypeId = request.PaymentTypeId,
       OfferCode = request.OfferCode,
      UserCardId = request.UserCardId,
            Notes = request.Notes
        };

 var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Add a payment card
    /// </summary>
    [HttpPost("payment/cards")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserCardDto>), 200)]
    public async Task<IActionResult> AddCard(
        [FromBody] AddCardRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
 if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new AddCardCommand
        {
            UserId = userId.Value,
   CardHolderName = request.CardHolderName,
            CardNumber = request.CardNumber,
    Cvv = request.Cvv,
  ExpiryMonth = request.ExpiryMonth,
         ExpiryYear = request.ExpiryYear,
   SetAsDefault = request.SetAsDefault,
 BillingAddressLine1 = request.BillingAddressLine1,
        BillingAddressLine2 = request.BillingAddressLine2,
            City = request.City,
            State = request.State,
      ZipCode = request.ZipCode,
  Country = request.Country
        };

     var result = await _mediator.Send(command, cancellationToken);
    return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get user's saved payment cards
    /// </summary>
    [HttpGet("payment/cards")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<UserCardDto>>), 200)]
    public async Task<IActionResult> GetUserCards(
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
      if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var query = new GetUserCardsQuery { UserId = userId.Value };
 var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get user's payment history
    /// </summary>
    [HttpGet("payment/history")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentHistoryDto>>), 200)]
    public async Task<IActionResult> GetPaymentHistory(
        CancellationToken cancellationToken)
  {
     var userId = User.GetUserId();
        if (userId == null)
        return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

      var query = new GetPaymentHistoryQuery { UserId = userId.Value };
        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Check user's onboarding status (for "Finish Setup" button)
    /// </summary>
    [HttpGet("onboarding/status")]
 [Authorize]
    [ProducesResponseType(typeof(ApiResponse<OnboardingStatusDto>), 200)]
    public async Task<IActionResult> CheckOnboardingStatus(
  CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
     return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var query = new CheckOnboardingStatusQuery { UserId = userId.Value };
      var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Check onboarding status by activation token (before user logs in)
    /// </summary>
    //[HttpPost("onboarding/status/token")]
    //[ProducesResponseType(typeof(ApiResponse<OnboardingStatusDto>), 200)]
    //public async Task<IActionResult> CheckOnboardingStatusByToken(
    //    [FromBody] CheckOnboardingByTokenRequest request,
    //    CancellationToken cancellationToken)
    //{
    //    // Verify token and get user
    //    var activationToken = await _unitOfWork.ActivationTokenRepository
    //        .GetValidTokenAsync(request.Token, cancellationToken);

    //    if (activationToken == null)
    //        return BadRequest(ApiResponse<object>.Failure("INVALID_TOKEN", "Invalid token"));

    //    var query = new CheckOnboardingStatusQuery { UserId = activationToken.UserId };
    //    var result = await _mediator.Send(query, cancellationToken);

    //    return result.IsSuccess ? Ok(result) : BadRequest(result);
    //}

    /// <summary>
    /// Select payment method and get plan details
    /// </summary>
    [HttpPost("payment/select-method")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SelectPaymentMethodResponseDto>), 200)]
    public async Task<IActionResult> SelectPaymentMethod(
        [FromBody] SelectPaymentMethodRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new SelectPaymentMethodCommand
        {
            UserId = userId.Value,
            SubscriptionPlanId = request.SubscriptionPlanId,
            PaymentTypeId = request.PaymentTypeId
        };

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Process wallet payment (mobile wallet)
    /// </summary>
    [HttpPost("payment/wallet")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProcessWalletPaymentResponseDto>), 200)]
    public async Task<IActionResult> ProcessWalletPayment(
        [FromBody] ProcessWalletPaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new ProcessWalletPaymentCommand
        {
            UserId = userId.Value,
            SubscriptionPlanId = request.SubscriptionPlanId,
            PhoneNumber = request.PhoneNumber,
            WalletProvider = request.WalletProvider,
            OfferCode = request.OfferCode
        };

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Process card payment with card details
    /// </summary>
    [HttpPost("payment/card")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProcessCardPaymentResponseDto>), 200)]
    public async Task<IActionResult> ProcessCardPayment(
        [FromBody] ProcessCardPaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<object>.Failure("UNAUTHORIZED", "Invalid token"));

        var command = new ProcessCardPaymentCommand
        {
            UserId = userId.Value,
            SubscriptionPlanId = request.SubscriptionPlanId,
            CardHolderName = request.CardHolderName,
            CardNumber = request.CardNumber,
            Cvv = request.Cvv,
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            OfferCode = request.OfferCode,
            SaveCard = request.SaveCard,
            BillingAddressLine1 = request.BillingAddressLine1,
            BillingAddressLine2 = request.BillingAddressLine2,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            Country = request.Country
        };

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Login as admin (no payment or subscription checks)
    /// </summary>
    [HttpPost("login/admin")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    public async Task<IActionResult> AdminLogin(
        [FromBody] LoginWithPasswordDto request,
        CancellationToken cancellationToken)
    {
        // Capture IP and UserAgent from HTTP context
        var command = new LoginWithPasswordCommand(
            request.Email,
            request.Password,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers["User-Agent"].ToString(),
            true // isAdminLogin
        );

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    ///// <summary>
    ///// Verify OTP and get JWT tokens
    ///// </summary>
    //[HttpPost("verify-otp")]
    //[ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
    //public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDto request, CancellationToken cancellationToken)
    //{
    //    var command = new VerifyOtpCommand
    //    {
    //        Email = request.Email,
    //        Password = request.Password,
    //        Otp = request.Otp
    //    };

    //    var result = await _mediator.Send(command, cancellationToken);

    //    if (result.IsSuccess)
    //    {
    //        return Ok(result);
    //    }

    //    return Unauthorized(result);
    //}

    ///// <summary>
    ///// Refresh access token using refresh token
    ///// </summary>
    //[HttpPost("refresh-token")]
    //[ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
    //public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
    //{
    //    var command = new RefreshTokenCommand
    //    {
    //        RefreshToken = request.RefreshToken
    //    };

    //    var result = await _mediator.Send(command, cancellationToken);

    //    if (result.IsSuccess)
    //    {
    //        return Ok(result);
    //    }

    //    return Unauthorized(result);
    //}

    ///// <summary>
    ///// Get all users (only name, address, email, phone number)
    ///// </summary>
    //[HttpGet("users")]
    //[ProducesResponseType(typeof(ApiResponse<List<UserListDto>>), StatusCodes.Status200OK)]
    //public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    //{
    //    var query = new GetAllUsersQuery();
    //    var users = await _mediator.Send(query, cancellationToken);
    //    return Ok(ApiResponse<List<UserListDto>>.Success(users));
    //}

    //[HttpPost("request-otp")]
    //public async Task<IActionResult> RequestOtp([FromBody] RequestOtpCommand command)
    //{
    //    await _mediator.Send(command);
    //    return Ok("OTP sent to your email");
    //}

}

