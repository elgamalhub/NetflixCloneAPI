using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Portal.Domain.Events;

public class UserRegisteredEventHandler : INotificationHandler<UserRegisteredEvent>
{
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<UserRegisteredEventHandler> logger)
    {
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task Handle(UserRegisteredEvent ev, CancellationToken cancellationToken)
    {
        try
        {
            // Get frontend URL from configuration
            var frontendBaseUrl = _configuration["Frontend:BaseUrl"] ?? "https://localhost:55823";
            var activationUrl = $"{frontendBaseUrl}/activate?token={ev.Token}";

            // Use template provider
            var htmlBody = EmailTemplateProvider.ActivationHtml(activationUrl);
            var textBody = EmailTemplateProvider.ActivationText(activationUrl);

            await _emailService.SendEmailAsync(
                ev.Email,
                "Activate Your Account",
                htmlBody,
                textBody,
                cancellationToken);

            _logger.LogInformation(
                "Activation email sent to {Email} for user {UserId}",
                ev.Email,
                ev.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send activation email to {Email}",
                ev.Email);
            // Don't throw - we don't want to fail the registration if email fails
        }
    }
}