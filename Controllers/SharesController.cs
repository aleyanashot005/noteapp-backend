using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteApp.API.Models;
using NoteApp.API.Services.Interfaces;
using System.Security.Claims;

namespace NoteApp.API.Controllers;

[ApiController]
[Route("api/notes/{noteId}/shares")]
[Authorize]
public class SharesController : ControllerBase
{
    private readonly IShareService _shares;

    public SharesController(IShareService shares) => _shares = shares;

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetEmail() =>
        User.FindFirstValue("email") ?? string.Empty;

    // GET api/notes/{noteId}/shares
    [HttpGet]
    public async Task<IActionResult> GetShares(Guid noteId)
    {
        var shares = await _shares.GetSharesForNoteAsync(noteId, GetUserId());
        return Ok(shares);
    }

    // POST api/notes/{noteId}/shares
    [HttpPost]
    public async Task<IActionResult> Share(Guid noteId, [FromBody] ShareRequest request)
    {
        if (!Enum.TryParse<SharePermission>(request.Permission, true, out var permission))
            return BadRequest("Permission must be 'View' or 'Edit'");

        var share = await _shares.ShareNoteAsync(noteId, GetUserId(), GetEmail(), request.Email, permission);
        if (share == null) return NotFound("Note not found or you don't own it");
        return Ok(share);
    }

    // DELETE api/notes/{noteId}/shares/{shareId}
    [HttpDelete("{shareId}")]
    public async Task<IActionResult> Revoke(Guid noteId, Guid shareId)
    {
        var revoked = await _shares.RevokeShareAsync(shareId, GetUserId());
        if (!revoked) return NotFound();
        return NoContent();
    }
}

public record ShareRequest(string Email, string Permission);
