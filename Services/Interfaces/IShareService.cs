using NoteApp.API.Models;

namespace NoteApp.API.Services.Interfaces;

public interface IShareService
{
    Task<NoteShare?> ShareNoteAsync(Guid noteId, Guid ownerId, string ownerEmail, string sharedWithEmail, SharePermission permission);
    Task<List<NoteShare>> GetSharesForNoteAsync(Guid noteId, Guid requestingUserId);
    Task<bool> RevokeShareAsync(Guid shareId, Guid ownerId);
    Task<List<SharedNoteDto>> GetNotesSharedWithMeAsync(string userEmail);
    Task<NoteShare?> GetSharePermissionAsync(Guid noteId, string userEmail);
}

public record SharedNoteDto(Note Note, string Permission);
