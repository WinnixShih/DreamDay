using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Services;

public class CommentService(DreamDbContext db) : ICommentService
{
    public async Task<List<CommentResponse>> GetByDreamAsync(string dreamShortId)
    {
        return await db.Comments
            .Where(c => c.DreamShortId == dreamShortId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => ToResponse(c))
            .ToListAsync();
    }

    public async Task<CommentResponse> CreateAsync(string dreamShortId, string userId, string userDisplayName, string content)
    {
        var comment = new Comment
        {
            DreamShortId = dreamShortId,
            UserId = userId,
            UserDisplayName = userDisplayName,
            Content = content,
        };
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        return ToResponse(comment);
    }

    public async Task<bool> DeleteAsync(Guid commentId, string userId)
    {
        var comment = await db.Comments.FindAsync(commentId);
        if (comment is null) return false;
        if (comment.UserId != userId) throw new UnauthorizedAccessException();
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return true;
    }

    private static CommentResponse ToResponse(Comment c) => new()
    {
        Id = c.Id,
        DreamShortId = c.DreamShortId,
        UserId = c.UserId,
        UserDisplayName = c.UserDisplayName,
        Content = c.Content,
        CreatedAt = c.CreatedAt,
    };
}
