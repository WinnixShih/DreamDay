namespace DreamJournal.API.DTOs;

public class CommentResponse
{
    public Guid Id { get; set; }
    public string DreamShortId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserDisplayName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
