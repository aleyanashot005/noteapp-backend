using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteApp.API.Data;
using NoteApp.API.Repositories.Interfaces;
using System.Security.Claims;

namespace NoteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IUserProfileRepository _userProfiles;

    public AdminController(AppDbContext db, IUserProfileRepository userProfiles)
    {
        _db = db;
        _userProfiles = userProfiles;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue("sub")!);

    private async Task<bool> IsAdminAsync() => await _userProfiles.IsAdminAsync(GetUserId());

    // GET api/admin/whoami  — temporary debug endpoint
    [HttpGet("whoami")]
    public async Task<IActionResult> WhoAmI()
    {
        var userId = GetUserId();
        var profile = await _db.UserProfiles.FindAsync(userId);
        return Ok(new
        {
            userId,
            claimedEmail = User.FindFirstValue("email"),
            profile = profile == null ? null : new { profile.UserId, profile.Email, profile.IsAdmin }
        });
    }

    // GET api/admin/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        if (!await IsAdminAsync()) return Forbid();

        var totalNotes = await _db.Notes.CountAsync();
        var archivedNotes = await _db.Notes.CountAsync(n => n.IsArchived);
        var encryptedNotes = await _db.Notes.CountAsync(n => n.IsEncrypted);
        var notesWithoutContent = await _db.Notes.CountAsync(n => n.Content == string.Empty);
        var totalUsers = await _db.UserProfiles.CountAsync();
        var totalShares = await _db.NoteShares.CountAsync();

        return Ok(new
        {
            totalNotes,
            archivedNotes,
            encryptedNotes,
            notesWithoutContent,
            totalUsers,
            totalShares
        });
    }

    // GET api/admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        if (!await IsAdminAsync()) return Forbid();

        var users = await _userProfiles.GetAllAsync();

        var stats = await _db.Notes
            .GroupBy(n => n.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                NoteCount = g.Count(),
                ArchivedCount = g.Count(n => n.IsArchived),
                EmptyContentCount = g.Count(n => n.Content == string.Empty)
            })
            .ToListAsync();

        var result = users.Select(u => new
        {
            u.UserId,
            u.Email,
            u.IsAdmin,
            u.CreatedAt,
            u.LastSeenAt,
            NoteCount = stats.FirstOrDefault(s => s.UserId == u.UserId)?.NoteCount ?? 0,
            ArchivedCount = stats.FirstOrDefault(s => s.UserId == u.UserId)?.ArchivedCount ?? 0,
            EmptyContentCount = stats.FirstOrDefault(s => s.UserId == u.UserId)?.EmptyContentCount ?? 0
        });

        return Ok(result);
    }

    // DELETE api/admin/notes/{id}
    [HttpDelete("notes/{id}")]
    public async Task<IActionResult> DeleteNote(Guid id)
    {
        if (!await IsAdminAsync()) return Forbid();

        var note = await _db.Notes.FindAsync(id);
        if (note == null) return NotFound();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH api/admin/users/{userId}/toggle-admin
    [HttpPatch("users/{userId}/toggle-admin")]
    public async Task<IActionResult> ToggleAdmin(Guid userId)
    {
        if (!await IsAdminAsync()) return Forbid();

        var profile = await _db.UserProfiles.FindAsync(userId);
        if (profile == null) return NotFound();

        profile.IsAdmin = !profile.IsAdmin;
        await _db.SaveChangesAsync();
        return Ok(new { profile.UserId, profile.Email, profile.IsAdmin });
    }
}
