namespace Application.Common.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody, string textBody, CancellationToken cancellationToken = default);
    Task SendOtpEmailAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default);
}


#region Old IEmailService
//namespace Portal.Application.Interfaces;

//public interface IEmailService
//{
//    Task SendOtpEmailAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default);
//    Task SendWelcomeEmailAsync(string toEmail, string userName, CancellationToken cancellationToken = default);
//    Task SendActivationEmailAsync(string toEmail, string activationLink, CancellationToken cancellationToken = default);
//}
#endregion