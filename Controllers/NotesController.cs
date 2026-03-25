using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteApp.API.Repositories.Interfaces;
using NoteApp.API.Services.Interfaces;
using System.Security.Claims;

namespace NoteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteService _notes;
    private readonly IShareService _shares;
    private readonly IUserProfileRepository _userProfiles;

    public NotesController(INoteService notes, IShareService shares, IUserProfileRepository userProfiles)
    {
        _notes = notes;
        _shares = shares;
        _userProfiles = userProfiles;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue("sub")!);

    private string GetEmail() =>
        User.FindFirstValue("email") ?? string.Empty;

    // GET api/notes?page=1&pageSize=20&includeArchived=false
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool includeArchived = false)
    {
        var email = GetEmail();
        if (!string.IsNullOrEmpty(email))
            await _userProfiles.UpsertAsync(GetUserId(), email);
        var (notes, total) = await _notes.GetAllAsync(GetUserId(), includeArchived, page, pageSize);
        return Ok(new { items = notes, totalCount = total, page, pageSize });
    }

    // GET api/notes/shared
    [HttpGet("shared")]
    public async Task<IActionResult> GetShared()
    {
        var shared = await _shares.GetNotesSharedWithMeAsync(GetEmail());
        return Ok(shared);
    }

    // GET api/notes/search?q=&includeArchived=false
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] bool includeArchived = false)
    {
        var notes = await _notes.SearchAsync(GetUserId(), q, includeArchived);
        return Ok(notes);
    }

    // GET api/notes/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var note = await _notes.GetByIdAsync(id, GetUserId(), GetEmail());
        if (note == null) return NotFound();
        return Ok(note);
    }

    // POST api/notes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NoteRequest request)
    {
        var note = await _notes.CreateAsync(GetUserId(), request.Title, request.Content, request.IsEncrypted, request.Color);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    // PUT api/notes/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] NoteRequest request)
    {
        var note = await _notes.UpdateAsync(id, GetUserId(), GetEmail(), request.Title, request.Content, request.Color);
        if (note == null) return NotFound();
        return Ok(note);
    }

    // PATCH api/notes/{id}/color
    [HttpPatch("{id}/color")]
    public async Task<IActionResult> UpdateColor(Guid id, [FromBody] ColorRequest request)
    {
        var note = await _notes.UpdateColorAsync(id, GetUserId(), request.Color);
        if (note == null) return NotFound();
        return Ok(note);
    }

    // DELETE api/notes/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _notes.DeleteAsync(id, GetUserId());
        if (!deleted) return NotFound();
        return NoContent();
    }

    // PATCH api/notes/{id}/archive
    [HttpPatch("{id}/archive")]
    public async Task<IActionResult> ToggleArchive(Guid id)
    {
        var note = await _notes.ToggleArchiveAsync(id, GetUserId());
        if (note == null) return NotFound();
        return Ok(note);
    }
}

public record NoteRequest(string Title, string Content, bool IsEncrypted = false, string? Color = null);
public record ColorRequest(string? Color);
