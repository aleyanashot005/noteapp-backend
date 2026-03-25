using Microsoft.EntityFrameworkCore;
using NoteApp.API.Data;
using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;

namespace NoteApp.API.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _db;

    public NotificationRepository(AppDbContext db) => _db = db;

    public Task<List<Notification>> GetForEmailAsync(string email)
        => _db.Notifications
            .Where(n => n.RecipientEmail == email)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

    public Task<Notification?> GetByIdAsync(Guid id)
        => _db.Notifications.FindAsync(id).AsTask();

    public async Task<Notification> CreateAsync(Notification notification)
    {
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
        return notification;
    }

    public async Task MarkAsReadAsync(Guid id)
    {
        var n = await _db.Notifications.FindAsync(id);
        if (n != null)
        {
            n.IsRead = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync(string email)
    {
        var list = await _db.Notifications
            .Where(n => n.RecipientEmail == email && !n.IsRead)
            .ToListAsync();
        list.ForEach(n => n.IsRead = true);
        await _db.SaveChangesAsync();
    }

    public Task<int> GetUnreadCountAsync(string email)
        => _db.Notifications.CountAsync(n => n.RecipientEmail == email && !n.IsRead);
}
