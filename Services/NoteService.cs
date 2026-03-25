using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;
using NoteApp.API.Services.Interfaces;

namespace NoteApp.API.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _notes;
    private readonly IShareRepository _shares;

    public NoteService(INoteRepository notes, IShareRepository shares)
    {
        _notes = notes;
        _shares = shares;
    }

    public Task<(List<Note> Notes, int TotalCount)> GetAllAsync(Guid userId, bool includeArchived, int page, int pageSize)
        => _notes.GetAllAsync(userId, includeArchived, page, pageSize);

    public async Task<Note?> GetByIdAsync(Guid id, Guid userId, string userEmail)
    {
        var note = await _notes.GetByIdAsync(id, userId);
        if (note != null) return note;

        // Check if shared with this user
        var share = await _shares.GetByNoteAndEmailAsync(id, userEmail);
        if (share != null)
            return await _notes.GetByIdAnyOwnerAsync(id);

        return null;
    }

    public Task<Note> CreateAsync(Guid userId, string title, string content, bool isEncrypted, string? color = null)
        => _notes.CreateAsync(new Note
        {
            UserId = userId,
            Title = title,
            Content = content,
            IsEncrypted = isEncrypted,
            Color = color
        });

    public async Task<Note?> UpdateAsync(Guid id, Guid userId, string userEmail, string title, string content, string? color = null)
    {
        var note = await _notes.GetByIdAsync(id, userId);
        if (note == null)
        {
            var share = await _shares.GetByNoteAndEmailAsync(id, userEmail);
            if (share == null || share.Permission != SharePermission.Edit) return null;
            note = await _notes.GetByIdAnyOwnerAsync(id);
            if (note == null) return null;
        }

        note.Title = title;
        note.Content = content;
        note.Color = color;
        note.UpdatedAt = DateTime.UtcNow;
        return await _notes.UpdateAsync(note);
    }

    public async Task<Note?> UpdateColorAsync(Guid id, Guid userId, string? color)
    {
        var note = await _notes.GetByIdAsync(id, userId);
        if (note == null) return null;
        note.Color = color;
        note.UpdatedAt = DateTime.UtcNow;
        return await _notes.UpdateAsync(note);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var note = await _notes.GetByIdAsync(id, userId);
        if (note == null) return false;
        await _notes.DeleteAsync(note);
        return true;
    }

    public Task<List<Note>> SearchAsync(Guid userId, string query, bool includeArchived)
        => _notes.SearchAsync(userId, query, includeArchived);

    public async Task<Note?> ToggleArchiveAsync(Guid id, Guid userId)
    {
        var note = await _notes.GetByIdAsync(id, userId);
        if (note == null) return null;
        note.IsArchived = !note.IsArchived;
        note.UpdatedAt = DateTime.UtcNow;
        return await _notes.UpdateAsync(note);
    }
}
