namespace NoteApp.API.Models;

public class NoteShare
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid NoteId { get; set; }
    public Note Note { get; set; } = null!;
    public Guid OwnerId { get; set; }
    public string SharedWithEmail { get; set; } = string.Empty;
    public SharePermission Permission { get; set; } = SharePermission.View;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum SharePermission { View, Edit }
