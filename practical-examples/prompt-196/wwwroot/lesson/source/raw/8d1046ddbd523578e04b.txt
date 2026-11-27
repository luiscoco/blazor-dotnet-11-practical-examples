using Microsoft.AspNetCore.SignalR;

namespace Example;
public sealed class WorkshopHub : Hub
{
    public async Task Join(string room)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(room, "^[a-z0-9-]{1,40}$"))
            throw new HubException("Invalid room");
        await Groups.AddToGroupAsync(Context.ConnectionId, room);
    }

    public Task Send(string room, string message)
    {
        if (message.Length > 500)
            throw new HubException("Message too long");
        return Clients.Group(room).SendAsync("message", Context.ConnectionId[..8], message);
    }
}
