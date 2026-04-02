namespace DreamJournal.API.Models;

public class DreamResonance
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;      // User.ShortId
    public string DreamShortId { get; set; } = string.Empty; // Dream.ShortId
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
