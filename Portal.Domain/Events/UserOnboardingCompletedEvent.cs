using MediatR;

namespace Portal.Domain.Events;

public class UserOnboardingCompletedEvent : INotification
{
    public Guid UserId { get; }
    public string Email { get; }
    public string PlanName { get; }

    public UserOnboardingCompletedEvent(Guid userId, string email, string planName)
    {
        UserId = userId;
        Email = email;
        PlanName = planName;
    }
}