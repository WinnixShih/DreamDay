using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface IDreamService
{
    Task<List<DreamResponse>> GetAllAsync();
    Task<DreamResponse?> GetByIdAsync(string id);
    Task<DreamResponse> CreateAsync(CreateDreamRequest request);
    Task<DreamResponse?> UpdateAsync(string id, UpdateDreamRequest request);
    Task<bool> DeleteAsync(string id);
    Task<DreamResponse?> AnalyzeAsync(string id);

    // Community
    Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null);
    Task<DreamResponse?> ShareDreamAsync(string id);
    Task<PublicDreamResponse?> ResonateDreamAsync(string id);
    Task<List<PublicDreamResponse>> GetSimilarDreamsAsync(string id);
}
