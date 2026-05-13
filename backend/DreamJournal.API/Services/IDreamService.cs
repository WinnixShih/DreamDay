using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface IDreamService
{
    // Authenticated operations (require userId = User.ShortId from JWT)
    Task<List<DreamResponse>> GetAllAsync(string userId);
    Task<DreamResponse?> GetByIdAsync(string id, string? userId);
    Task<DreamResponse> CreateAsync(CreateDreamRequest request, string userId);
    Task<DreamResponse?> UpdateAsync(string id, UpdateDreamRequest request, string userId);
    Task<bool> DeleteAsync(string id, string userId);
    Task<DreamResponse?> AnalyzeAsync(string id, string userId);
    Task<DreamResponse?> ShareDreamAsync(string id, string userId);

    // Stats
    Task<DreamStatsResponse> GetStatsAsync(string userId, int days);

    // Pattern analysis
    Task<PatternAnalysisResponse> AnalyzePatternsAsync(string userId, int days);

    // Community (public, no auth required)
    Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null, string? currentUserId = null);
    Task<PublicDreamResponse?> ResonateDreamAsync(string id, string userId);
    Task<PublicDreamResponse?> UnresonateDreamAsync(string id, string userId);
    Task<List<PublicDreamResponse>> GetSimilarDreamsAsync(string id);
}
