using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Portal.WebApi;

[Authorize] // Require authentication for SignalR connections
public class NotificationHub : Hub
{
  /// <summary>
    /// Automatically add users to appropriate groups when they connect
    /// Groups: AdminGroup, AdultGroup, KidsGroup, ProfileGroup
    /// </summary>
    public override async Task OnConnectedAsync()
    {
     var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
   ?? Context.User?.FindFirst("sub")?.Value;
        
      var role = Context.User?.FindFirst("role")?.Value 
            ?? Context.User?.FindFirst(ClaimTypes.Role)?.Value;
 
        var profileType = Context.User?.FindFirst("ProfileType")?.Value;
   
        Console.WriteLine($"[SignalR] User connected - UserId: {userId}, Role: {role}, ProfileType: {profileType}, ConnectionId: {Context.ConnectionId}");
        
    // Determine which group to join based on role and profile type
  if (role == "Admin")
        {
  await Groups.AddToGroupAsync(Context.ConnectionId, "AdminGroup");
     Console.WriteLine($"[SignalR] Added to AdminGroup - ConnectionId: {Context.ConnectionId}");
        }
        else if (role == "Subscriber" || role == "subscriber")
      {
            // Handle subscriber types: Adult or Kids
         var profileTypeLower = (profileType ?? "").ToLower();
       
        if (profileTypeLower.Contains("kid") || profileTypeLower.Contains("child") || profileTypeLower.Contains("children"))
       {
              await Groups.AddToGroupAsync(Context.ConnectionId, "KidsGroup");
                Console.WriteLine($"[SignalR] Added to KidsGroup - ConnectionId: {Context.ConnectionId}");
 }
  else if (profileTypeLower.Contains("adult") || profileTypeLower == "adult")
         {
     await Groups.AddToGroupAsync(Context.ConnectionId, "AdultGroup");
              Console.WriteLine($"[SignalR] Added to AdultGroup - ConnectionId: {Context.ConnectionId}");
      }
  else
            {
      // Default to ProfileGroup for subscribers without clear profile type
     await Groups.AddToGroupAsync(Context.ConnectionId, "ProfileGroup");
      Console.WriteLine($"[SignalR] Added to ProfileGroup (default) - ConnectionId: {Context.ConnectionId}");
       }
        }
     else
        {
  // Default to ProfileGroup for regular users/profiles
            await Groups.AddToGroupAsync(Context.ConnectionId, "ProfileGroup");
            Console.WriteLine($"[SignalR] Added to ProfileGroup - ConnectionId: {Context.ConnectionId}");
  }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Clean up when user disconnects
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
        ?? Context.User?.FindFirst("sub")?.Value;
        
 Console.WriteLine($"[SignalR] User disconnected - UserId: {userId}, ConnectionId: {Context.ConnectionId}");
        
        // Remove from all groups (SignalR handles this automatically, but we log it)
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Manually add connection to a specific group
    /// </summary>
    public async Task AddToGroup(string groupName)
    {
   await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        Console.WriteLine($"[SignalR] Manually added to {groupName} - ConnectionId: {Context.ConnectionId}");
    }

    /// <summary>
    /// Manually remove connection from a specific group
    /// </summary>
    public async Task RemoveFromGroup(string groupName)
    {
      await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
 Console.WriteLine($"[SignalR] Manually removed from {groupName} - ConnectionId: {Context.ConnectionId}");
    }
}
