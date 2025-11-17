using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Extensions;
using Portal.Application.DTOs.Auth;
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
using Portal.Application.Queries.Auth;
using Portal.Application.UseCases.Auth.Activation.CheckOnboardingStatus;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans;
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
        [FromBody] SetPasswordCommand command,
        CancellationToken cancellationToken)
    {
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
    [ProducesResponseType(typeof(ApiResponse<ChoosePlanResponseDto>), 200)]
    public async Task<IActionResult> ChoosePlan(
        [FromBody] ChoosePlanCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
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


#region Old AuthController
//using Microsoft.AspNetCore.Mvc;
//using MediatR;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Commands.Auth;
//using Portal.Application.Queries.Auth;
//using Portal.Shared.DTOs;

//namespace Portal.WebApi.Controllers;

//[ApiController]
//[Route("api/[controller]")]
//public class AuthController : ControllerBase
//{
//    private readonly IMediator _mediator;
//    private readonly ILogger<AuthController> _logger;

//    public AuthController(IMediator mediator, ILogger<AuthController> logger)
//    {
//        _mediator = mediator;
//        _logger = logger;
//    }

//    /// <summary>
//    /// Register a new user (Customer or Seller)
//    /// </summary>
//    [HttpPost("register")]
//    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status201Created)]
//    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status400BadRequest)]
//    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
//    {
//        var result = await _mediator.Send(command, cancellationToken);

//        if (result.IsSuccess)
//        {
//            return CreatedAtAction(nameof(Register), result);
//        }

//        return BadRequest(result);
//    }

//    /// <summary>
//    /// Login with email and password (generates OTP)
//    /// </summary>
//    [HttpPost("login")]
//    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status401Unauthorized)]
//    public async Task<IActionResult> Login([FromBody] LoginUserCommand command, CancellationToken cancellationToken)
//    {
//        var result = await _mediator.Send(command, cancellationToken);

//        if (result.IsSuccess)
//        {
//            return Ok(result);
//        }

//        return Unauthorized(result);
//    }

//    /// <summary>
//    /// Verify OTP and get JWT tokens
//    /// </summary>
//    [HttpPost("verify-otp")]
//    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
//    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDto request, CancellationToken cancellationToken)
//    {
//        var command = new VerifyOtpCommand
//        {
//            Email = request.Email,
//            Password = request.Password,
//            Otp = request.Otp
//        };

//        var result = await _mediator.Send(command, cancellationToken);

//        if (result.IsSuccess)
//        {
//            return Ok(result);
//        }

//        return Unauthorized(result);
//    }

//    /// <summary>
//    /// Refresh access token using refresh token
//    /// </summary>
//    [HttpPost("refresh-token")]
//    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
//    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
//    {
//        var command = new RefreshTokenCommand
//        {
//            RefreshToken = request.RefreshToken
//        };

//        var result = await _mediator.Send(command, cancellationToken);

//        if (result.IsSuccess)
//        {
//            return Ok(result);
//        }

//        return Unauthorized(result);
//    }

//    /// <summary>
//    /// Get all users (only name, address, email, phone number)
//    /// </summary>
//    [HttpGet("users")]
//    [ProducesResponseType(typeof(ApiResponse<List<UserListDto>>), StatusCodes.Status200OK)]
//    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
//    {
//        var query = new GetAllUsersQuery();
//        var users = await _mediator.Send(query, cancellationToken);
//        return Ok(ApiResponse<List<UserListDto>>.Success(users));
//    }

//    /// <summary>
//    /// Send activation link to email
//    /// </summary>
//    [HttpPost("send-activation-link")]
//    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
//    public async Task<IActionResult> SendActivationLink([FromBody] SendActivationLinkRequestDto request, CancellationToken cancellationToken)
//    {
//        var command = new SendActivationLinkCommand { Email = request.Email };
//        var result = await _mediator.Send(command, cancellationToken);
//        if (result.IsSuccess)
//        {
//            return Ok(result);
//        }
//        return BadRequest(result);
//    }
//}
#endregion

