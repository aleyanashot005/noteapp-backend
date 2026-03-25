namespace NoteApp.API.Models;

public class UserProfile
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
}
