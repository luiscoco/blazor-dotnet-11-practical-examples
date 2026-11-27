using Microsoft.AspNetCore.SignalR;

namespace Example;
[Microsoft.AspNetCore.Authorization.Authorize]
public sealed class WorkshopHub : Hub
{
    private string Room => Context.UserIdentifier ?? throw new HubException("Sign in required");

    public Task Join(string ignored) => Groups.AddToGroupAsync(Context.ConnectionId, Room);
    public Task Send(string ignored, string message)
    {
        if (message.Length > 500)
            throw new HubException("Message too long");
        return Clients.Group(Room).SendAsync("message", Context.User?.Identity?.Name ?? "Member", message);
    }
}
