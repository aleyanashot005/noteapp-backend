using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NoteApp.API.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var email = Context.User?.FindFirst("email")?.Value;
        if (!string.IsNullOrEmpty(email))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"email:{email}");

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var email = Context.User?.FindFirst("email")?.Value;
        if (!string.IsNullOrEmpty(email))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"email:{email}");

        await base.OnDisconnectedAsync(exception);
    }
}
