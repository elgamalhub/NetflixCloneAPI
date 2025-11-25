using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Enums;
using Portal.Domain.Events;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ApiResponse<ForgotPasswordResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public ForgotPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IEmailService emailService,
        ILogger<ForgotPasswordCommandHandler> logger,
        IMediator mediator,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _emailService = emailService;
        _logger = logger;
        _mediator = mediator;
        _configuration = configuration;
    }

    public async Task<ApiResponse<ForgotPasswordResponseDto>> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return ApiResponse<ForgotPasswordResponseDto>.Failure(
                    "INVALID_EMAIL",
                    "Email is required.");

            var email = request.Email.Trim().ToLowerInvariant();

            // Check if user exists
            var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Password reset requested for non-existent email: {Email}", email);
                // For security, don't reveal if email exists or not
                return ApiResponse<ForgotPasswordResponseDto>.Success(
                    new ForgotPasswordResponseDto
                    {
                        Message = "If your email is registered, you will receive a password reset link."
                    });
            }

            // Check if user is active
            if (!user.IsActive)
            {
                _logger.LogWarning("Password reset requested for inactive user: {Email}", email);
                return ApiResponse<ForgotPasswordResponseDto>.Failure(
                    "ACCOUNT_INACTIVE",
                    "Your account is inactive. Please contact support.");
            }

            // Invalidate old reset tokens for this user
            await _unitOfWork.ActivationTokenRepository.InvalidateUserTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate reset password token
            var token = _jwtService.GenerateResetPasswordToken(user.Email);

            // Save token to database
            var resetToken = new UserToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Email = user.Email,
                Token = token,
                TokenType = TokenType.ResetPassword,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1), // 1 hour validity
                IsUsed = false,
                IsRevoked = false
            };

            await _unitOfWork.ActivationTokenRepository.AddAsync(resetToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Get frontend URL from configuration
            var frontendUrl = _configuration["FrontEnd:URL"]?.TrimEnd('/') ?? "http://localhost:5500";
            var resetUrl = $"{frontendUrl}/auth/forgot-password/reset-password?token={token}";
            
            var subject = "Reset Your Password - Portal Netflix";
            var htmlBody = GetModernPasswordResetEmailTemplate(resetUrl, user.Email);
            var textBody = $"Reset your password by clicking this link: {resetUrl}\n\nThis link will expire in 1 hour.\n\nIf you didn't request this, please ignore this email.";

            await _emailService.SendEmailAsync(user.Email, subject, htmlBody, textBody, cancellationToken);

            _logger.LogInformation("Password reset email sent to {Email}", email);

            return ApiResponse<ForgotPasswordResponseDto>.Success(
                new ForgotPasswordResponseDto
                {
                    Message = "Password reset link sent to your email.",
                    Token = token // Include for testing in Swagger
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing forgot password request for {Email}", request.Email);
            return ApiResponse<ForgotPasswordResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }

    private string GetModernPasswordResetEmailTemplate(string resetUrl, string userEmail)
    {
        return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Reset Your Password</title>
    <style>
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 20px;
            line-height: 1.6;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
        }}
        .header {{
            background: linear-gradient(135deg, #E50914 0%, #B20710 100%);
            padding: 40px 30px;
            text-align: center;
            position: relative;
        }}
        .header::before {{
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: url('data:image/svg+xml,<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg""><defs><pattern id=""grid"" width=""20"" height=""20"" patternUnits=""userSpaceOnUse""><path d=""M 20 0 L 0 0 0 20"" fill=""none"" stroke=""rgba(255,255,255,0.05)"" stroke-width=""1""/></pattern></defs><rect width=""100"" height=""100"" fill=""url(%23grid)""/>');
            opacity: 0.1;
        }}
        .logo {{
            position: relative;
            z-index: 1;
        }}
        .logo h1 {{
            color: #ffffff;
            font-size: 42px;
            font-weight: 700;
            letter-spacing: 2px;
            margin: 0;
            text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.3);
        }}
        .logo p {{
            color: rgba(255, 255, 255, 0.9);
            font-size: 14px;
            margin-top: 8px;
            letter-spacing: 1px;
        }}
        .content {{
            padding: 50px 40px;
            background: #ffffff;
        }}
        .icon-container {{
            text-align: center;
            margin-bottom: 30px;
        }}
        .icon {{
            width: 80px;
            height: 80px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.4);
        }}
        .icon svg {{
            width: 40px;
            height: 40px;
            fill: white;
        }}
        h2 {{
            color: #2d3748;
            font-size: 28px;
            margin-bottom: 20px;
            text-align: center;
            font-weight: 600;
        }}
        .message {{
            color: #4a5568;
            font-size: 16px;
            margin-bottom: 25px;
            text-align: center;
            line-height: 1.8;
        }}
        .email-highlight {{
            color: #667eea;
            font-weight: 600;
            background: rgba(102, 126, 234, 0.1);
            padding: 2px 8px;
            border-radius: 4px;
        }}
        .button-container {{
            text-align: center;
            margin: 40px 0;
        }}
        .reset-button {{
            display: inline-block;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: #ffffff !important;
            text-decoration: none;
            padding: 16px 48px;
            border-radius: 50px;
            font-size: 16px;
            font-weight: 600;
            letter-spacing: 0.5px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.4);
            transition: all 0.3s ease;
            text-transform: uppercase;
        }}
        .reset-button:hover {{
            transform: translateY(-2px);
            box-shadow: 0 15px 40px rgba(102, 126, 234, 0.5);
        }}
        .divider {{
            height: 1px;
            background: linear-gradient(to right, transparent, #e2e8f0, transparent);
            margin: 30px 0;
        }}
        .info-box {{
            background: linear-gradient(135deg, #f7fafc 0%, #edf2f7 100%);
            border-left: 4px solid #667eea;
            padding: 20px;
            border-radius: 8px;
            margin: 25px 0;
        }}
        .info-box p {{
            color: #4a5568;
            font-size: 14px;
            margin: 8px 0;
        }}
        .info-box strong {{
            color: #2d3748;
        }}
        .warning {{
            background: linear-gradient(135deg, #fff5f5 0%, #fed7d7 100%);
            border-left: 4px solid #E50914;
            padding: 20px;
            border-radius: 8px;
            margin: 25px 0;
        }}
        .warning p {{
            color: #742a2a;
            font-size: 14px;
            margin: 0;
        }}
        .footer {{
            background: #f7fafc;
            padding: 30px 40px;
            text-align: center;
            border-top: 1px solid #e2e8f0;
        }}
        .footer p {{
            color: #718096;
            font-size: 13px;
            margin: 8px 0;
        }}
        .footer a {{
            color: #667eea;
            text-decoration: none;
            font-weight: 600;
        }}
        .footer a:hover {{
            text-decoration: underline;
        }}
        .social-links {{
            margin-top: 20px;
        }}
        .social-links a {{
            display: inline-block;
            margin: 0 8px;
            color: #718096;
            transition: color 0.3s ease;
        }}
        .social-links a:hover {{
            color: #667eea;
        }}
        @media only screen and (max-width: 600px) {{
            .content {{
                padding: 30px 20px;
            }}
            .header {{
                padding: 30px 20px;
            }}
            .logo h1 {{
                font-size: 32px;
            }}
            h2 {{
                font-size: 24px;
            }}
            .reset-button {{
                padding: 14px 36px;
                font-size: 14px;
            }}
        }}
    </style>
</head>
<body>
    <div class=""email-container"">
        <div class=""header"">
            <div class=""logo"">
                <h1>PORTAL</h1>
                <p>Your Entertainment Hub</p>
            </div>
        </div>
        
        <div class=""content"">
            <div class=""icon-container"">
                <div class=""icon"">
                    <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"">
                        <path d=""M12 1L3 5v6c0 5.55 3.84 10.74 9 12 5.16-1.26 9-6.45 9-12V5l-9-4zm-1 6h2v2h-2V7zm0 4h2v6h-2v-6z""/>
                    </svg>
                </div>
            </div>
            
            <h2>Reset Your Password</h2>
            
            <p class=""message"">
                Hello! We received a request to reset the password for your Portal Netflix account 
                <span class=""email-highlight"">{userEmail}</span>
            </p>
            
            <p class=""message"">
                Click the button below to create a new password. This link is valid for <strong>1 hour</strong> only.
            </p>
            
            <div class=""button-container"">
                <a href=""{resetUrl}"" class=""reset-button"">Reset Password</a>
            </div>
            
            <div class=""divider""></div>
            
            <div class=""info-box"">
                <p><strong>🔒 Security Tips:</strong></p>
                <p>• Use a unique password that you don't use for other accounts</p>
                <p>• Make it at least 8 characters long</p>
                <p>• Include a mix of letters, numbers, and symbols</p>
                <p>• Avoid using personal information</p>
            </div>
            
            <div class=""warning"">
                <p>
                    <strong>⚠️ Didn't request this?</strong><br>
                    If you didn't request a password reset, please ignore this email or contact our support team immediately. 
                    Your account is still secure.
                </p>
            </div>
            
            <div class=""divider""></div>
            
            <p class=""message"" style=""font-size: 13px; color: #718096;"">
                If the button doesn't work, copy and paste this link into your browser:<br>
                <a href=""{resetUrl}"" style=""color: #667eea; word-break: break-all;"">{resetUrl}</a>
            </p>
        </div>
        
        <div class=""footer"">
            <p><strong>Portal Netflix</strong></p>
            <p>Your trusted entertainment streaming platform</p>
            <p>
                Need help? <a href=""mailto:support@portalnetflix.com"">Contact Support</a>
            </p>
            <div class=""social-links"">
                <a href=""#"">Facebook</a> | 
                <a href=""#"">Twitter</a> | 
                <a href=""#"">Instagram</a>
            </div>
            <p style=""margin-top: 20px; font-size: 12px;"">
                © 2024 Portal Netflix. All rights reserved.
            </p>
        </div>
    </div>
</body>
</html>";
    }
}
