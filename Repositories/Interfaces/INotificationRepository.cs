using NoteApp.API.Models;

namespace NoteApp.API.Repositories.Interfaces;

public interface INotificationRepository
{
    Task<List<Notification>> GetForEmailAsync(string email);
    Task<Notification?> GetByIdAsync(Guid id);
    Task<Notification> CreateAsync(Notification notification);
    Task MarkAsReadAsync(Guid id);
    Task MarkAllAsReadAsync(string email);
    Task<int> GetUnreadCountAsync(string email);
}
