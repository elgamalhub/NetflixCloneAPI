
using Microsoft.AspNetCore.SignalR;


public class NotificationHub : Hub
{
    // Automatically add users to UserGroup when they connect
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "UserGroup");
        await base.OnConnectedAsync();
    }

    // Optional: Clean up when user disconnects
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "UserGroup");
        await base.OnDisconnectedAsync(exception);
    }
}