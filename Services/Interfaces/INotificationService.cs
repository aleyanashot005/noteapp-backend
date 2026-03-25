using NoteApp.API.Models;

namespace NoteApp.API.Services.Interfaces;

public interface INotificationService
{
    Task<List<Notification>> GetForUserAsync(string email);
    Task<int> GetUnreadCountAsync(string email);
    Task CreateAndSendAsync(string recipientEmail, string message, Guid? noteId);
    Task MarkAsReadAsync(Guid id, string userEmail);
    Task MarkAllAsReadAsync(string email);
}
