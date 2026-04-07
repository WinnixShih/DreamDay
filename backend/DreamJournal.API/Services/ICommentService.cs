using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface ICommentService
{
    Task<List<CommentResponse>> GetByDreamAsync(string dreamShortId);
    Task<CommentResponse> CreateAsync(string dreamShortId, string userId, string userDisplayName, string content);
    Task<bool> DeleteAsync(Guid commentId, string userId);
}
