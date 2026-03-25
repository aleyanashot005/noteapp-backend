using Microsoft.EntityFrameworkCore;
using NoteApp.API.Data;
using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;

namespace NoteApp.API.Repositories;

public class ShareRepository : IShareRepository
{
    private readonly AppDbContext _db;

    public ShareRepository(AppDbContext db) => _db = db;

    public Task<List<NoteShare>> GetSharesForNoteAsync(Guid noteId)
        => _db.NoteShares.Where(s => s.NoteId == noteId).ToListAsync();

    public Task<NoteShare?> GetByIdAsync(Guid id)
        => _db.NoteShares.FindAsync(id).AsTask();

    public Task<NoteShare?> GetByNoteAndEmailAsync(Guid noteId, string email)
        => _db.NoteShares.FirstOrDefaultAsync(s => s.NoteId == noteId && s.SharedWithEmail == email);

    public async Task<NoteShare> CreateAsync(NoteShare share)
    {
        _db.NoteShares.Add(share);
        await _db.SaveChangesAsync();
        return share;
    }

    public async Task UpdateAsync(NoteShare share)
    {
        _db.NoteShares.Update(share);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(NoteShare share)
    {
        _db.NoteShares.Remove(share);
        await _db.SaveChangesAsync();
    }

    public async Task<List<(Note Note, SharePermission Permission)>> GetNotesSharedWithEmailAsync(string email)
    {
        return await _db.NoteShares
            .Where(s => s.SharedWithEmail == email)
            .Include(s => s.Note)
            .Select(s => new ValueTuple<Note, SharePermission>(s.Note, s.Permission))
            .ToListAsync();
    }
}
