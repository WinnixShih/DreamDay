using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace DreamJournal.API.Services;

public class DreamService : IDreamService
{
    private readonly DreamDbContext _db;
    private readonly IAiService _ai;
    private readonly IMemoryCache _cache;

    public DreamService(DreamDbContext db, IAiService ai, IMemoryCache cache)
    {
        _db = db;
        _ai = ai;
        _cache = cache;
    }

    // Resolve ShortId → Guid (returns null if user not found)
    private async Task<Guid?> GetUserGuidAsync(string shortId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.ShortId == shortId);
        return user?.Id;
    }

    public async Task<List<DreamResponse>> GetAllAsync(string userId)
    {
        var dreams = await _db.Dreams
            .Include(d => d.User)
            .Where(d => d.User != null && d.User.ShortId == userId)
            .OrderByDescending(d => d.DreamDate)
            .ToListAsync();
        return dreams.Select(d => ToResponse(d)).ToList();
    }

    public async Task<DreamResponse?> GetByIdAsync(string id, string? userId)
    {
        var dream = await _db.Dreams
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;
        var isOwner = userId != null && dream.User?.ShortId == userId;
        // Private dreams are only accessible by the owner
        if (!dream.IsPublic && !isOwner)
            throw new UnauthorizedAccessException("NOT_OWNER");
        return ToResponse(dream, isOwner);
    }

    public async Task<DreamResponse> CreateAsync(CreateDreamRequest request, string userId)
    {
        var userGuid = await GetUserGuidAsync(userId);
        if (userGuid == null)
            throw new UnauthorizedAccessException("USER_NOT_FOUND");
        var dream = new Dream
        {
            Title = request.Title,
            Content = request.Content,
            DreamDate = request.DreamDate,
            Emotion = request.Emotion,
            DreamType = request.DreamType,
            UserId = userGuid
        };
        _db.Dreams.Add(dream);
        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<DreamResponse?> UpdateAsync(string id, UpdateDreamRequest request, string userId)
    {
        var dream = await _db.Dreams
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;
        if (dream.User is null || dream.User.ShortId != userId)
            throw new UnauthorizedAccessException("NOT_OWNER");

        dream.Title = request.Title;
        dream.Content = request.Content;
        dream.DreamDate = request.DreamDate;
        dream.Emotion = request.Emotion;
        dream.DreamType = request.DreamType;

        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<bool> DeleteAsync(string id, string userId)
    {
        var dream = await _db.Dreams
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return false;
        if (dream.User is null || dream.User.ShortId != userId)
            throw new UnauthorizedAccessException("NOT_OWNER");

        _db.Dreams.Remove(dream);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<DreamResponse?> AnalyzeAsync(string id, string userId)
    {
        var dream = await _db.Dreams
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;
        if (dream.User is null || dream.User.ShortId != userId)
            throw new UnauthorizedAccessException("NOT_OWNER");

        dream.Analysis = await _ai.AnalyzeDreamAsync(dream);
        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<DreamResponse?> ShareDreamAsync(string id, string userId)
    {
        var dream = await _db.Dreams
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;
        if (dream.User is null || dream.User.ShortId != userId)
            throw new UnauthorizedAccessException("NOT_OWNER");

        if (!dream.IsPublic)
        {
            // 公開：若無 Tags 則自動產生
            if (dream.Tags.Length == 0)
                dream.Tags = await _ai.GenerateTagsAsync(dream.Title, dream.Content);

            dream.IsPublic = true;
        }
        else
        {
            // 取消公開：Tags 保留
            dream.IsPublic = false;
        }

        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<DreamStatsResponse> GetStatsAsync(string userId, int days)
    {
        var cutoff = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-days));
        var dreams = await _db.Dreams
            .Include(d => d.User)
            .Where(d => d.User != null && d.User.ShortId == userId && d.DreamDate >= cutoff)
            .OrderBy(d => d.DreamDate)
            .ToListAsync();

        var emotionValues = new Dictionary<DreamEmotion, double>
        {
            { DreamEmotion.Happy,   5 },
            { DreamEmotion.Excited, 4 },
            { DreamEmotion.Peaceful,3 },
            { DreamEmotion.Neutral, 2 },
            { DreamEmotion.Anxious, 1 },
            { DreamEmotion.Fearful, 0 },
        };

        var entries = dreams.Select(d => new DreamStatsEntry(
            d.DreamDate.ToString("yyyy-MM-dd"),
            emotionValues[d.Emotion],
            d.Emotion.ToString()
        )).ToList();

        return new DreamStatsResponse(entries);
    }

    public async Task<PatternAnalysisResponse> AnalyzePatternsAsync(string userId, int days)
    {
        var cutoff = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-days));
        var dreams = await _db.Dreams
            .Include(d => d.User)
            .Where(d => d.User != null && d.User.ShortId == userId && d.DreamDate >= cutoff)
            .OrderByDescending(d => d.DreamDate)
            .ToListAsync();

        if (dreams.Count < 3)
            throw new InvalidOperationException("NOT_ENOUGH_DREAMS");

        var cacheKey = $"patterns:{userId}:{days}:{dreams.Count}";
        if (_cache.TryGetValue(cacheKey, out PatternAnalysisResponse? cached) && cached is not null)
            return cached;

        var result = await _ai.AnalyzePatternsAsync(dreams);
        _cache.Set(cacheKey, result, TimeSpan.FromHours(24));
        return result;
    }

    public async Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null, string? currentUserId = null)
    {
        var query = _db.Dreams.Where(d => d.IsPublic);

        if (!string.IsNullOrWhiteSpace(tag))
            query = query.Where(d => d.Tags.Contains(tag));

        var dreams = await query
            .OrderByDescending(d => d.CreatedAt)
            .Take(50)
            .ToListAsync();

        HashSet<string> resonatedIds = [];
        if (currentUserId is not null)
        {
            var dreamIds = dreams.Select(d => d.ShortId).ToList();
            resonatedIds = (await _db.DreamResonances
                .Where(r => r.UserId == currentUserId && dreamIds.Contains(r.DreamShortId))
                .Select(r => r.DreamShortId)
                .ToListAsync())
                .ToHashSet();
        }

        return dreams.Select(d => ToPublicResponse(d, resonatedIds.Contains(d.ShortId))).ToList();
    }

    public async Task<PublicDreamResponse?> ResonateDreamAsync(string id, string userId)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id && d.IsPublic);
        if (dream is null) return null;

        var alreadyResonated = await _db.DreamResonances
            .AnyAsync(r => r.UserId == userId && r.DreamShortId == id);
        if (alreadyResonated) throw new InvalidOperationException("already_resonated");

        _db.DreamResonances.Add(new Models.DreamResonance { UserId = userId, DreamShortId = id });
        dream.ResonanceCount++;
        await _db.SaveChangesAsync();
        return ToPublicResponse(dream, hasResonated: true);
    }

    public async Task<PublicDreamResponse?> UnresonateDreamAsync(string id, string userId)
    {
        var resonance = await _db.DreamResonances
            .FirstOrDefaultAsync(r => r.UserId == userId && r.DreamShortId == id);
        if (resonance is null) return null;

        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id && d.IsPublic);
        if (dream is null) return null;

        _db.DreamResonances.Remove(resonance);
        dream.ResonanceCount = Math.Max(0, dream.ResonanceCount - 1);
        await _db.SaveChangesAsync();
        return ToPublicResponse(dream, hasResonated: false);
    }

    public async Task<List<PublicDreamResponse>> GetSimilarDreamsAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null || dream.Tags.Length == 0) return [];

        // TODO: 當公開夢境數量大時，考慮改用 raw SQL 的 array intersection 以避免全表載入
        // 取公開夢境（排除自身）
        var candidates = await _db.Dreams
            .Where(d => d.IsPublic && d.ShortId != id)
            .ToListAsync();

        return candidates
            .Select(d => (Dream: d, Score: d.Tags.Intersect(dream.Tags).Count()))
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(3)
            .Select(x => ToPublicResponse(x.Dream))
            .ToList();
    }

    private static DreamResponse ToResponse(Dream dream, bool isOwner = true) => new()
    {
        Id = dream.ShortId,
        Title = dream.Title,
        Content = dream.Content,
        DreamDate = dream.DreamDate,
        Emotion = dream.Emotion,
        DreamType = dream.DreamType,
        Analysis = dream.Analysis,
        Tags = dream.Tags,
        IsPublic = dream.IsPublic,
        ResonanceCount = dream.ResonanceCount,
        CreatedAt = dream.CreatedAt,
        UpdatedAt = dream.UpdatedAt,
        IsOwner = isOwner
    };

    private static PublicDreamResponse ToPublicResponse(Dream dream, bool hasResonated = false) => new()
    {
        Id = dream.ShortId,
        Title = dream.Title,
        Content = dream.Content,
        DreamDate = dream.DreamDate,
        Emotion = dream.Emotion,
        DreamType = dream.DreamType,
        Tags = dream.Tags,
        ResonanceCount = dream.ResonanceCount,
        HasResonated = hasResonated
    };
}
