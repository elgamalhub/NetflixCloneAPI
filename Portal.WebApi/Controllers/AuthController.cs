using Microsoft.AspNetCore.Mvc;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Application.Commands.Auth;
using Portal.Application.Queries.Auth;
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
    /// Register a new user (Customer or Seller)
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
 
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(Register), result);
        }

        return BadRequest(result);
    }

    /// <summary>
    /// Login with email and password (generates OTP)
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
    
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return Unauthorized(result);
    }

    /// <summary>
    /// Verify OTP and get JWT tokens
    /// </summary>
    [HttpPost("verify-otp")]
    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDto request, CancellationToken cancellationToken)
    {
        var command = new VerifyOtpCommand
        {
            Email = request.Email,
            Password = request.Password,
            Otp = request.Otp
        };

        var result = await _mediator.Send(command, cancellationToken);
  
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return Unauthorized(result);
    }

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<VerifyOtpResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand
        {
            RefreshToken = request.RefreshToken
        };

        var result = await _mediator.Send(command, cancellationToken);
      
        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return Unauthorized(result);
    }

    /// <summary>
    /// Get all users (only name, address, email, phone number)
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(ApiResponse<List<UserListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var query = new GetAllUsersQuery();
        var users = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<List<UserListDto>>.Success(users));
    }

    /// <summary>
    /// Send activation link to email
    /// </summary>
    [HttpPost("send-activation-link")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendActivationLink([FromBody] SendActivationLinkRequestDto request, CancellationToken cancellationToken)
    {
        var command = new SendActivationLinkCommand { Email = request.Email };
        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
}
