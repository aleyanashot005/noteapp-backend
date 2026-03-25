using Microsoft.AspNetCore.SignalR;
using NoteApp.API.Hubs;
using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;
using NoteApp.API.Services.Interfaces;

namespace NoteApp.API.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repo;
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationService(INotificationRepository repo, IHubContext<NotificationHub> hub)
    {
        _repo = repo;
        _hub = hub;
    }

    public Task<List<Notification>> GetForUserAsync(string email)
        => _repo.GetForEmailAsync(email);

    public Task<int> GetUnreadCountAsync(string email)
        => _repo.GetUnreadCountAsync(email);

    public async Task CreateAndSendAsync(string recipientEmail, string message, Guid? noteId)
    {
        var notification = await _repo.CreateAsync(new Notification
        {
            RecipientEmail = recipientEmail,
            Message = message,
            NoteId = noteId
        });

        await _hub.Clients
            .Group($"email:{recipientEmail}")
            .SendAsync("ReceiveNotification", new
            {
                notification.Id,
                notification.Message,
                notification.NoteId,
                notification.CreatedAt
            });
    }

    public async Task MarkAsReadAsync(Guid id, string userEmail)
    {
        var n = await _repo.GetByIdAsync(id);
        if (n != null && n.RecipientEmail == userEmail)
            await _repo.MarkAsReadAsync(id);
    }

    public Task MarkAllAsReadAsync(string email)
        => _repo.MarkAllAsReadAsync(email);
}
