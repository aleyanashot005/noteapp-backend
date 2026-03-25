using NoteApp.API.Models;

namespace NoteApp.API.Repositories.Interfaces;

public interface INoteRepository
{
    Task<(List<Note> Notes, int TotalCount)> GetAllAsync(Guid userId, bool includeArchived, int page, int pageSize);
    Task<Note?> GetByIdAsync(Guid id, Guid userId);
    Task<Note?> GetByIdAnyOwnerAsync(Guid id);
    Task<Note> CreateAsync(Note note);
    Task<Note> UpdateAsync(Note note);
    Task DeleteAsync(Note note);
    Task<List<Note>> SearchAsync(Guid userId, string query, bool includeArchived);
}
