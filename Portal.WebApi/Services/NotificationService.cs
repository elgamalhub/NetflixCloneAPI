using Microsoft.AspNetCore.SignalR;
using Portal.Application.Interfaces;

namespace Portal.WebApi.Services;

/// <summary>
/// Implementation of notification service using SignalR
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IHubContext<NotificationHub> hubContext,
        ILogger<NotificationService> logger)
    {
        _hubContext = hubContext;
  _logger = logger;
    }

    public async Task SendToAdminsAsync(string message, CancellationToken cancellationToken = default)
    {
        try
      {
   await _hubContext.Clients.Group("AdminGroup")
.SendAsync("ReceiveNotification", message, cancellationToken);
    
            _logger.LogInformation("Notification sent to AdminGroup: {Message}", message);
 }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Failed to send notification to AdminGroup");
       throw;
  }
    }

    public async Task SendToAdultsAsync(string message, CancellationToken cancellationToken = default)
    {
        try
  {
 await _hubContext.Clients.Group("AdultGroup")
   .SendAsync("ReceiveNotification", message, cancellationToken);
  
    _logger.LogInformation("Notification sent to AdultGroup: {Message}", message);
        }
        catch (Exception ex)
    {
      _logger.LogError(ex, "Failed to send notification to AdultGroup");
       throw;
    }
    }

   public async Task SendToKidsAsync(string message, CancellationToken cancellationToken = default)
    {
      try
     {
 await _hubContext.Clients.Group("KidsGroup")
    .SendAsync("ReceiveNotification", message, cancellationToken);
     
      _logger.LogInformation("Notification sent to KidsGroup: {Message}", message);
      }
catch (Exception ex)
        {
       _logger.LogError(ex, "Failed to send notification to KidsGroup");
     throw;
        }
 }

    public async Task SendToAllProfilesAsync(string message, CancellationToken cancellationToken = default)
    {
        try
      {
     await _hubContext.Clients.Group("ProfileGroup")
    .SendAsync("ReceiveNotification", message, cancellationToken);
  
    _logger.LogInformation("Notification sent to ProfileGroup: {Message}", message);
 }
        catch (Exception ex)
        {
_logger.LogError(ex, "Failed to send notification to ProfileGroup");
     throw;
        }
    }

 public async Task SendToAllSubscribersAsync(string message, CancellationToken cancellationToken = default)
    {
 try
        {
var tasks = new List<Task>
   {
       _hubContext.Clients.Group("AdultGroup").SendAsync("ReceiveNotification", message, cancellationToken),
       _hubContext.Clients.Group("KidsGroup").SendAsync("ReceiveNotification", message, cancellationToken),
  _hubContext.Clients.Group("ProfileGroup").SendAsync("ReceiveNotification", message, cancellationToken)
       };

       await Task.WhenAll(tasks);
            
       _logger.LogInformation("Notification sent to all subscribers: {Message}", message);
  }
        catch (Exception ex)
        {
        _logger.LogError(ex, "Failed to send notification to all subscribers");
       throw;
}
    }

public async Task SendToAllAsync(string message, CancellationToken cancellationToken = default)
    {
     try
  {
     var tasks = new List<Task>
     {
   _hubContext.Clients.Group("AdminGroup").SendAsync("ReceiveNotification", message, cancellationToken),
            _hubContext.Clients.Group("AdultGroup").SendAsync("ReceiveNotification", message, cancellationToken),
      _hubContext.Clients.Group("KidsGroup").SendAsync("ReceiveNotification", message, cancellationToken),
       _hubContext.Clients.Group("ProfileGroup").SendAsync("ReceiveNotification", message, cancellationToken)
         };

    await Task.WhenAll(tasks);
  
          _logger.LogInformation("Notification sent to all users: {Message}", message);
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Failed to send notification to all users");
       throw;
 }
    }

 public async Task SendToGroupAsync(string groupName, string message, CancellationToken cancellationToken = default)
  {
try
        {
     await _hubContext.Clients.Group(groupName)
      .SendAsync("ReceiveNotification", message, cancellationToken);
  
     _logger.LogInformation("Notification sent to {GroupName}: {Message}", groupName, message);
     }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Failed to send notification to {GroupName}", groupName);
   throw;
        }
    }
}
