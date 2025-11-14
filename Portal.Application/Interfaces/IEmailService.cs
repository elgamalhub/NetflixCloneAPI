namespace Portal.Application.Interfaces;

public interface IEmailService
{
    Task SendOtpEmailAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default);
    Task SendWelcomeEmailAsync(string toEmail, string userName, CancellationToken cancellationToken = default);
    Task SendActivationEmailAsync(string toEmail, string activationLink, CancellationToken cancellationToken = default);
}
