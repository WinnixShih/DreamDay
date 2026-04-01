using NanoidDotNet;

namespace DreamJournal.API.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ShortId { get; set; } = Nanoid.Generate(size: 21);
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Dream> Dreams { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
