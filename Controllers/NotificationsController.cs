using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteApp.API.Services.Interfaces;
using System.Security.Claims;

namespace NoteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications) => _notifications = notifications;

    private string GetEmail() =>
        User.FindFirstValue("email") ?? string.Empty;
    // Note: MapInboundClaims=false keeps "email" as-is from the Supabase JWT

    // GET api/notifications
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _notifications.GetForUserAsync(GetEmail());
        return Ok(list);
    }

    // GET api/notifications/unread-count
    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount()
    {
        var count = await _notifications.GetUnreadCountAsync(GetEmail());
        return Ok(new { count });
    }

    // PATCH api/notifications/{id}/read
    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _notifications.MarkAsReadAsync(id, GetEmail());
        return NoContent();
    }

    // PATCH api/notifications/read-all
    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notifications.MarkAllAsReadAsync(GetEmail());
        return NoContent();
    }
}
