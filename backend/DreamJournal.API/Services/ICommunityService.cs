using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface ICommunityService
{
    Task<CommunityInsightsResponse> GetInsightsAsync();
}
