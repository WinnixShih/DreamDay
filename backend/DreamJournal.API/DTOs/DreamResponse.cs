using DreamJournal.API.Models;

namespace DreamJournal.API.DTOs;

public class DreamResponse
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateOnly DreamDate { get; set; }
    public DreamEmotion Emotion { get; set; }
    public DreamType DreamType { get; set; }
    public string? Analysis { get; set; }
    public string[] Tags { get; set; } = [];
    public bool IsPublic { get; set; }
    public int ResonanceCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsOwner { get; set; }
}
