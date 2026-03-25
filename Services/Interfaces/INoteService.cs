using NoteApp.API.Models;

namespace NoteApp.API.Services.Interfaces;

public interface INoteService
{
    Task<(List<Note> Notes, int TotalCount)> GetAllAsync(Guid userId, bool includeArchived, int page, int pageSize);
    Task<Note?> GetByIdAsync(Guid id, Guid userId, string userEmail);
    Task<Note> CreateAsync(Guid userId, string title, string content, bool isEncrypted, string? color = null);
    Task<Note?> UpdateAsync(Guid id, Guid userId, string userEmail, string title, string content, string? color = null);
    Task<Note?> UpdateColorAsync(Guid id, Guid userId, string? color);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<List<Note>> SearchAsync(Guid userId, string query, bool includeArchived);
    Task<Note?> ToggleArchiveAsync(Guid id, Guid userId);
}
