using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;
using NoteApp.API.Services.Interfaces;

namespace NoteApp.API.Services;

public class ShareService : IShareService
{
    private readonly IShareRepository _shares;
    private readonly INoteRepository _notes;
    private readonly INotificationService _notifications;

    public ShareService(IShareRepository shares, INoteRepository notes, INotificationService notifications)
    {
        _shares = shares;
        _notes = notes;
        _notifications = notifications;
    }

    public async Task<NoteShare?> ShareNoteAsync(Guid noteId, Guid ownerId, string ownerEmail, string sharedWithEmail, SharePermission permission)
    {
        var note = await _notes.GetByIdAsync(noteId, ownerId);
        if (note == null) return null;

        var existing = await _shares.GetByNoteAndEmailAsync(noteId, sharedWithEmail);
        if (existing != null)
        {
            existing.Permission = permission;
            await _shares.UpdateAsync(existing);
            return existing;
        }

        var share = await _shares.CreateAsync(new NoteShare
        {
            NoteId = noteId,
            OwnerId = ownerId,
            SharedWithEmail = sharedWithEmail,
            Permission = permission
        });

        await _notifications.CreateAndSendAsync(
            sharedWithEmail,
            $"{ownerEmail} shared a note \"{note.Title}\" with you ({permission} access)",
            noteId);

        return share;
    }

    public Task<List<NoteShare>> GetSharesForNoteAsync(Guid noteId, Guid requestingUserId)
        => _shares.GetSharesForNoteAsync(noteId);

    public async Task<bool> RevokeShareAsync(Guid shareId, Guid ownerId)
    {
        var share = await _shares.GetByIdAsync(shareId);
        if (share == null || share.OwnerId != ownerId) return false;
        await _shares.DeleteAsync(share);
        return true;
    }

    public async Task<List<SharedNoteDto>> GetNotesSharedWithMeAsync(string userEmail)
    {
        var items = await _shares.GetNotesSharedWithEmailAsync(userEmail);
        return items.Select(x => new SharedNoteDto(x.Note, x.Permission.ToString())).ToList();
    }

    public Task<NoteShare?> GetSharePermissionAsync(Guid noteId, string userEmail)
        => _shares.GetByNoteAndEmailAsync(noteId, userEmail);
}
