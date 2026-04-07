namespace DreamJournal.API.Models;

public class Comment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DreamShortId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;      // User.ShortId
    public string UserDisplayName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
