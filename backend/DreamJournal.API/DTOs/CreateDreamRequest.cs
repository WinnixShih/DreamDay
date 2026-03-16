using System.ComponentModel.DataAnnotations;
using DreamJournal.API.Models;

namespace DreamJournal.API.DTOs;

public class CreateDreamRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(50000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public DateOnly DreamDate { get; set; }

    public DreamEmotion Emotion { get; set; } = DreamEmotion.Neutral;
    public DreamType DreamType { get; set; } = DreamType.Normal;
}
