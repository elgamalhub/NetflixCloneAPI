using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Interfaces;

namespace Portal.WebApi.Controllers;

/// <summary>
/// Controller for testing and sending notifications to different user groups
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(
        INotificationService notificationService,
  ILogger<NotificationsController> logger)
    {
   _notificationService = notificationService;
     _logger = logger;
    }

  /// <summary>
    /// Send notification to all administrators
    /// </summary>
  [HttpPost("admins")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToAdmins(
        [FromBody] NotificationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
     await _notificationService.SendToAdminsAsync(request.Message, cancellationToken);
     return Ok(new { success = true, message = "Notification sent to admins" });
        }
        catch (Exception ex)
        {
       _logger.LogError(ex, "Failed to send notification to admins");
       return StatusCode(500, new { success = false, error = "Failed to send notification" });
        }
    }

    /// <summary>
    /// Send notification to all adult profiles
    /// </summary>
    [HttpPost("adults")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToAdults(
        [FromBody] NotificationRequest request,
        CancellationToken cancellationToken)
    {
        try
 {
   await _notificationService.SendToAdultsAsync(request.Message, cancellationToken);
            return Ok(new { success = true, message = "Notification sent to adult profiles" });
        }
  catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send notification to adults");
   return StatusCode(500, new { success = false, error = "Failed to send notification" });
        }
    }

    /// <summary>
    /// Send notification to all kids profiles
 /// </summary>
    [HttpPost("kids")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToKids(
        [FromBody] NotificationRequest request,
      CancellationToken cancellationToken)
    {
        try
        {
await _notificationService.SendToKidsAsync(request.Message, cancellationToken);
            return Ok(new { success = true, message = "Notification sent to kids profiles" });
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Failed to send notification to kids");
  return StatusCode(500, new { success = false, error = "Failed to send notification" });
        }
    }

    /// <summary>
    /// Send notification to all subscribers (Adult + Kids + Profile groups)
    /// </summary>
    [HttpPost("subscribers")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToAllSubscribers(
  [FromBody] NotificationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
 await _notificationService.SendToAllSubscribersAsync(request.Message, cancellationToken);
            return Ok(new { success = true, message = "Notification sent to all subscribers" });
        }
      catch (Exception ex)
        {
  _logger.LogError(ex, "Failed to send notification to subscribers");
      return StatusCode(500, new { success = false, error = "Failed to send notification" });
   }
    }

    /// <summary>
    /// Send notification to all users (Admins + All Subscribers)
    /// </summary>
    [HttpPost("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToAll(
     [FromBody] NotificationRequest request,
        CancellationToken cancellationToken)
    {
        try
  {
     await _notificationService.SendToAllAsync(request.Message, cancellationToken);
            return Ok(new { success = true, message = "Notification sent to all users" });
        }
   catch (Exception ex)
      {
 _logger.LogError(ex, "Failed to send notification to all users");
       return StatusCode(500, new { success = false, error = "Failed to send notification" });
    }
    }

    /// <summary>
/// Send notification to a specific group
    /// </summary>
    [HttpPost("group/{groupName}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendToGroup(
        string groupName,
        [FromBody] NotificationRequest request,
        CancellationToken cancellationToken)
    {
 var validGroups = new[] { "AdminGroup", "AdultGroup", "KidsGroup", "ProfileGroup" };
      
 if (!validGroups.Contains(groupName))
        {
            return BadRequest(new 
            { 
           success = false, 
    error = $"Invalid group name. Valid groups: {string.Join(", ", validGroups)}" 
         });
      }

        try
        {
 await _notificationService.SendToGroupAsync(groupName, request.Message, cancellationToken);
  return Ok(new { success = true, message = $"Notification sent to {groupName}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send notification to group {GroupName}", groupName);
 return StatusCode(500, new { success = false, error = "Failed to send notification" });
  }
    }

    /// <summary>
    /// Test endpoint to send a sample notification to all groups
    /// </summary>
    [HttpPost("test")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendTestNotification(CancellationToken cancellationToken)
    {
        var results = new Dictionary<string, bool>();

   try
        {
          // Test AdminGroup
            await _notificationService.SendToAdminsAsync(
       "Test notification for Admins - This is a test message", 
    cancellationToken);
    results["AdminGroup"] = true;
        }
      catch (Exception ex)
        {
    _logger.LogError(ex, "Failed to send test to AdminGroup");
     results["AdminGroup"] = false;
   }

 try
        {
         // Test AdultGroup
     await _notificationService.SendToAdultsAsync(
      "Test notification for Adult Profiles - This is a test message", 
cancellationToken);
      results["AdultGroup"] = true;
   }
    catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send test to AdultGroup");
          results["AdultGroup"] = false;
   }

     try
  {
       // Test KidsGroup
   await _notificationService.SendToKidsAsync(
        "Test notification for Kids Profiles - This is a test message", 
  cancellationToken);
            results["KidsGroup"] = true;
    }
        catch (Exception ex)
        {
      _logger.LogError(ex, "Failed to send test to KidsGroup");
 results["KidsGroup"] = false;
        }

      try
        {
        // Test ProfileGroup
  await _notificationService.SendToAllProfilesAsync(
    "Test notification for All Profiles - This is a test message", 
cancellationToken);
      results["ProfileGroup"] = true;
        }
      catch (Exception ex)
      {
            _logger.LogError(ex, "Failed to send test to ProfileGroup");
     results["ProfileGroup"] = false;
        }

        return Ok(new 
 { 
            success = true, 
      message = "Test notifications sent",
          results
        });
    }
}

/// <summary>
/// Request model for sending notifications
/// </summary>
public class NotificationRequest
{
    public string Message { get; set; } = string.Empty;
}
