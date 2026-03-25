using NoteApp.API.Models;

namespace NoteApp.API.Repositories.Interfaces;

public interface IShareRepository
{
    Task<List<NoteShare>> GetSharesForNoteAsync(Guid noteId);
    Task<NoteShare?> GetByIdAsync(Guid id);
    Task<NoteShare?> GetByNoteAndEmailAsync(Guid noteId, string email);
    Task<NoteShare> CreateAsync(NoteShare share);
    Task UpdateAsync(NoteShare share);
    Task DeleteAsync(NoteShare share);
    Task<List<(Note Note, SharePermission Permission)>> GetNotesSharedWithEmailAsync(string email);
}
