using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Services;

public class DreamService : IDreamService
{
    private readonly DreamDbContext _db;
    private readonly IAnthropicService _anthropic;

    public DreamService(DreamDbContext db, IAnthropicService anthropic)
    {
        _db = db;
        _anthropic = anthropic;
    }

    public async Task<List<DreamResponse>> GetAllAsync()
    {
        var dreams = await _db.Dreams
            .OrderByDescending(d => d.DreamDate)
            .ToListAsync();
        return dreams.Select(ToResponse).ToList();
    }

    public async Task<DreamResponse?> GetByIdAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        return dream is null ? null : ToResponse(dream);
    }

    public async Task<DreamResponse> CreateAsync(CreateDreamRequest request)
    {
        var dream = new Dream
        {
            Title = request.Title,
            Content = request.Content,
            DreamDate = request.DreamDate,
            Emotion = request.Emotion,
            DreamType = request.DreamType
        };
        _db.Dreams.Add(dream);
        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<DreamResponse?> UpdateAsync(string id, UpdateDreamRequest request)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;

        dream.Title = request.Title;
        dream.Content = request.Content;
        dream.DreamDate = request.DreamDate;
        dream.Emotion = request.Emotion;
        dream.DreamType = request.DreamType;

        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return false;

        _db.Dreams.Remove(dream);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<DreamResponse?> AnalyzeAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;

        dream.Analysis = await _anthropic.AnalyzeDreamAsync(dream);
        await _db.SaveChangesAsync();
        return ToResponse(dream);
    }

    public async Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null)
    {
        var query = _db.Dreams.Where(d => d.IsPublic);

        if (!string.IsNullOrWhiteSpace(tag))
            query = query.Where(d => d.Tags.Contains(tag));

        var dreams = await query
            .OrderByDescending(d => d.CreatedAt)
            .Take(50)
            .ToListAsync();

        return dreams.Select(ToPublicResponse).ToList();
    }

    public async Task<DreamResponse?> ShareDreamAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
        if (dream is null) return null;

        if (!dream.IsPublic)
        {
            // 公開：若無 Tags 則自動產生
            if (dream.Tags.Length == 0)
                dream.Tags = await _anthropic.GenerateTagsAsync(dream.Title, dream.Content);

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

    public async Task<PublicDreamResponse?> ResonateDreamAsync(string id)
    {
        var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id && d.IsPublic);
        if (dream is null) return null;

        dream.ResonanceCount++;
        await _db.SaveChangesAsync();
        return ToPublicResponse(dream);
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

    private static DreamResponse ToResponse(Dream dream) => new()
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
        UpdatedAt = dream.UpdatedAt
    };

    private static PublicDreamResponse ToPublicResponse(Dream dream) => new()
    {
        Id = dream.ShortId,
        Title = dream.Title,
        Content = dream.Content,
        DreamDate = dream.DreamDate,
        Emotion = dream.Emotion,
        DreamType = dream.DreamType,
        Tags = dream.Tags,
        ResonanceCount = dream.ResonanceCount
    };
}
