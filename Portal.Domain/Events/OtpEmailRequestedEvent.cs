using MediatR;

namespace Domain.Events;

public record OtpEmailRequestedEvent(string Email, string OtpCode) : INotification;
