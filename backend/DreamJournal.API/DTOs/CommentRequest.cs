using System.ComponentModel.DataAnnotations;

namespace DreamJournal.API.DTOs;

public class CommentRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;
}
