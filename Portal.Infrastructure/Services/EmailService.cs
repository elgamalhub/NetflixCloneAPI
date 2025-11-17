using Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Portal.Application.Interfaces;

namespace Infrastructure;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody, string textBody, CancellationToken cancellationToken = default)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlBody,
                TextBody = textBody
            };

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls, cancellationToken);
            await smtp.AuthenticateAsync(_settings.SmtpUser, _settings.SmtpPass, cancellationToken);
            await smtp.SendAsync(email, cancellationToken);

            _logger.LogInformation("Email sent to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email sending failed to {Email}", toEmail);
            throw;
        }
    }

    public async Task SendOtpEmailAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default)
    {
        await SendEmailAsync(
            toEmail,
            "Your OTP Code",
            EmailTemplateProvider.OtpHtml(otpCode),
            EmailTemplateProvider.OtpText(otpCode),
            cancellationToken);
    }
}


#region Old EmailService
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;
//using Portal.Application.Interfaces;
//using System.Net;
//using System.Net.Mail;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Portal.Infrastructure.Services;

//public class EmailService : IEmailService
//{
//    private readonly ILogger<EmailService> _logger;
//    private readonly IConfiguration _configuration;

//    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
//    {
//        _logger = logger;
//        _configuration = configuration;
//    }

//    public async Task SendOtpEmailAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default)
//    {
//      try
//      {
//            var subject = "Your OTP Code";
//  var body = $@"
//   <h2>Your OTP Code</h2>
//        <p>Your one-time password is: <strong>{otpCode}</strong></p>
//              <p>This code will expire in 5 minutes.</p>
//    <p>If you did not request this code, please ignore this email.</p>
//            ";

// await SendEmailAsync(toEmail, subject, body, cancellationToken);
//    _logger.LogInformation("OTP email sent to {Email}", toEmail);
//        }
//        catch (Exception ex)
//        {
//          _logger.LogError(ex, "Failed to send OTP email to {Email}", toEmail);
//    // Log to console for development
//   Console.WriteLine($"==========================================");
//    Console.WriteLine($"OTP Email to: {toEmail}");
//          Console.WriteLine($"OTP Code: {otpCode}");
//            Console.WriteLine($"==========================================");
// }
//    }

//    public async Task SendWelcomeEmailAsync(string toEmail, string userName, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            var subject = "Welcome to Portal App";
//            var body = $@"
//                <h2>Welcome, {userName}!</h2>
//     <p>Thank you for registering with Portal App.</p>
//     <p>We're excited to have you on board.</p>
//     ";

//   await SendEmailAsync(toEmail, subject, body, cancellationToken);
//     _logger.LogInformation("Welcome email sent to {Email}", toEmail);
//        }
//     catch (Exception ex)
//        {
//            _logger.LogError(ex, "Failed to send welcome email to {Email}", toEmail);
//   // Log to console for development
//     Console.WriteLine($"==========================================");
//            Console.WriteLine($"Welcome Email to: {toEmail}");
//    Console.WriteLine($"Welcome, {userName}!");
//            Console.WriteLine($"==========================================");
//        }
//    }

//    public async Task SendActivationEmailAsync(string toEmail, string activationLink, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//       var baseUrl = _configuration["FrontEnd:BaseUrl"] ?? "http://localhost:4200/signup?";
//       var subject = "Activate Your Account";
//        var body = $@"
//     <h2>Activate Your Account</h2>
//  <p>Please click the link below to activate your account:</p>
//   <p><a href='{baseUrl}{activationLink}' style='background-color: #4CAF50; color: white; padding: 14px 20px; text-decoration: none; border-radius: 4px; display: inline-block;'>Activate Account</a></p>
//   <p>Or copy and paste this link into your browser:</p>
// <p>{baseUrl}{activationLink}</p>
//<p>If you did not request this, please ignore this email.</p>
//   ";

//      await SendEmailAsync(toEmail, subject, body, cancellationToken);
//        _logger.LogInformation("Activation email sent to {Email}", toEmail);
//        }
//     catch (Exception ex)
//        {
// _logger.LogError(ex, "Failed to send activation email to {Email}", toEmail);
//            throw;
//  }
//    }

//    private async Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken)
//    {
//        var smtpServer = _configuration["Email:SmtpServer"] ?? "smtp.gmail.com";
//    var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
//     var senderEmail = _configuration["Email:SenderEmail"];
//        var senderPassword = _configuration["Email:SenderPassword"];
//        var senderName = _configuration["Email:SenderName"] ?? "Portal App";

//        if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
//      {
//      _logger.LogWarning("Email configuration is missing. Email not sent.");
//    Console.WriteLine($"==========================================");
//Console.WriteLine($"Email to: {toEmail}");
//            Console.WriteLine($"Subject: {subject}");
//         Console.WriteLine($"Body: {htmlBody}");
//   Console.WriteLine($"==========================================");
//     return;
//        }

//        var mailMessage = new MailMessage
//        {
//    From = new MailAddress(senderEmail, senderName),
//         Subject = subject,
//            Body = htmlBody,
//      IsBodyHtml = true
//        };
//        mailMessage.To.Add(toEmail);

//        using var smtpClient = new SmtpClient(smtpServer, smtpPort)
//        {
//      Credentials = new NetworkCredential(senderEmail, senderPassword),
//  EnableSsl = true,
//          Timeout = 10000
//        };

//        await smtpClient.SendMailAsync(mailMessage, cancellationToken);
//    }
//}
#endregion