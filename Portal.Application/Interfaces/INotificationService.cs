namespace Portal.Application.Interfaces;

/// <summary>
/// Service for sending notifications through SignalR
/// </summary>
public interface INotificationService
{
 /// <summary>
    /// Send notification to Admin group
    /// </summary>
    Task SendToAdminsAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to Adult profiles group
    /// </summary>
    Task SendToAdultsAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to Kids profiles group
    /// </summary>
    Task SendToKidsAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to all profiles (default group)
    /// </summary>
    Task SendToAllProfilesAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to all subscribers (Adult + Kids + ProfileGroup)
    /// </summary>
    Task SendToAllSubscribersAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to all users (Admin + All Subscribers)
    /// </summary>
    Task SendToAllAsync(string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send notification to a specific group
    /// </summary>
    Task SendToGroupAsync(string groupName, string message, CancellationToken cancellationToken = default);
}
