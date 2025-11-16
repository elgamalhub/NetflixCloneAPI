using Application.Common.Interfaces;
using Domain.Events;
using MediatR;

namespace Portal.Application.Features.Auth.Commands.RequestOtp;

public class OtpEmailRequestedHandler : INotificationHandler<OtpEmailRequestedEvent>
{
    private readonly IEmailService _emailService;

    public OtpEmailRequestedHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task Handle(OtpEmailRequestedEvent notification, CancellationToken cancellationToken)
    {
        await _emailService.SendOtpEmailAsync(notification.Email, notification.OtpCode, cancellationToken);
    }
}
