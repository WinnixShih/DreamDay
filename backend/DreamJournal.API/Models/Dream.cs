using NanoidDotNet;
using Pgvector;

namespace DreamJournal.API.Models;

public class Dream
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ShortId { get; set; } = Nanoid.Generate(size: 8);
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateOnly DreamDate { get; set; }
    public DreamEmotion Emotion { get; set; }
    public DreamType DreamType { get; set; }
    public string? Analysis { get; set; }
    public string[] Tags { get; set; } = [];
    public bool IsPublic { get; set; } = false;
    public int ResonanceCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Vector? Embedding { get; set; }

    // Auth relationship (nullable for transition period)
    public Guid? UserId { get; set; }
    public User? User { get; set; }
}
