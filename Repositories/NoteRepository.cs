using Microsoft.EntityFrameworkCore;
using NoteApp.API.Data;
using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;

namespace NoteApp.API.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _db;

    public NoteRepository(AppDbContext db) => _db = db;

    public async Task<(List<Note> Notes, int TotalCount)> GetAllAsync(Guid userId, bool includeArchived, int page, int pageSize)
    {
        var query = _db.Notes.Where(n => n.UserId == userId);
        if (!includeArchived)
            query = query.Where(n => !n.IsArchived);

        var total = await query.CountAsync();
        var notes = await query
            .OrderByDescending(n => n.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (notes, total);
    }

    public Task<Note?> GetByIdAsync(Guid id, Guid userId)
        => _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    public Task<Note?> GetByIdAnyOwnerAsync(Guid id)
        => _db.Notes.FirstOrDefaultAsync(n => n.Id == id);

    public async Task<Note> CreateAsync(Note note)
    {
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task<Note> UpdateAsync(Note note)
    {
        _db.Notes.Update(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task DeleteAsync(Note note)
    {
        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Note>> SearchAsync(Guid userId, string query, bool includeArchived)
    {
        var q = _db.Notes.Where(n => n.UserId == userId &&
            (n.Title.ToLower().Contains(query.ToLower()) ||
             n.Content.ToLower().Contains(query.ToLower())));
        if (!includeArchived)
            q = q.Where(n => !n.IsArchived);
        return await q.OrderByDescending(n => n.UpdatedAt).ToListAsync();
    }
}
