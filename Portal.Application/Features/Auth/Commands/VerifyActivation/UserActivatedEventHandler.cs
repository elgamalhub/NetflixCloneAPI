using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Events;

public class UserActivatedEventHandler : INotificationHandler<UserActivatedEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<UserActivatedEventHandler> _logger;

    public UserActivatedEventHandler(
        IEmailService emailService,
        ILogger<UserActivatedEventHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(UserActivatedEvent ev, CancellationToken cancellationToken)
    {
        try
        {
            // Extract user name from email (before @)
            var userName = ev.Email.Split('@')[0];

            // Use template provider
            var htmlBody = EmailTemplateProvider.WelcomeHtml(userName);
            var textBody = EmailTemplateProvider.WelcomeText(userName);

            await _emailService.SendEmailAsync(
                ev.Email,
                "Welcome to Our Portal! 🎉",
                htmlBody,
                textBody,
                cancellationToken);

            _logger.LogInformation(
                "Welcome email sent to {Email} for user {UserId}",
                ev.Email,
                ev.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send welcome email to {Email}",
                ev.Email);
            // Don't throw - welcome email is non-critical
        }
    }
}