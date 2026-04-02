using DreamJournal.API.Models;

namespace DreamJournal.API.DTOs;

public class PublicDreamResponse
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateOnly DreamDate { get; set; }
    public DreamEmotion Emotion { get; set; }
    public DreamType DreamType { get; set; }
    public string[] Tags { get; set; } = [];
    public int ResonanceCount { get; set; }
    public bool HasResonated { get; set; }
}
