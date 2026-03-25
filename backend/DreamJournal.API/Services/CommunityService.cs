using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Services;

public class CommunityService : ICommunityService
{
    private readonly DreamDbContext _db;

    public CommunityService(DreamDbContext db)
    {
        _db = db;
    }

    public async Task<CommunityInsightsResponse> GetInsightsAsync()
    {
        var cutoff = DateTime.UtcNow.AddDays(-7);

        // TODO: 資料量增大後，改用 DB 端聚合查詢（GroupBy in SQL）取代全表載入
        var publicDreams = await _db.Dreams
            .Where(d => d.IsPublic)
            .ToListAsync();

        var recentPublic = publicDreams
            .Where(d => d.CreatedAt >= cutoff)
            .ToList();

        // 熱門 Tags（近 7 天）
        var topTags = recentPublic
            .SelectMany(d => d.Tags)
            .GroupBy(t => t)
            .OrderByDescending(g => g.Count())
            .Take(10)
            .Select(g => g.Key)
            .ToList();

        // 情緒分布（全部公開）
        var total = publicDreams.Count;
        var emotionDist = publicDreams
            .GroupBy(d => d.Emotion.ToString())
            .ToDictionary(g => g.Key, g => total > 0 ? Math.Round((double)g.Count() / total, 4) : 0.0);

        // 夢境類型分布（全部公開）
        var typeDist = publicDreams
            .GroupBy(d => d.DreamType.ToString())
            .ToDictionary(g => g.Key, g => total > 0 ? Math.Round((double)g.Count() / total, 4) : 0.0);

        return new CommunityInsightsResponse
        {
            TopTags = topTags,
            EmotionDistribution = emotionDist,
            DreamTypeDistribution = typeDist,
            TotalPublicDreams = total
        };
    }
}
