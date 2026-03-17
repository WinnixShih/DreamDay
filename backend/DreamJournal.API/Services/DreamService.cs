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

    private static DreamResponse ToResponse(Dream dream) => new()
    {
        Id = dream.ShortId,
        Title = dream.Title,
        Content = dream.Content,
        DreamDate = dream.DreamDate,
        Emotion = dream.Emotion,
        DreamType = dream.DreamType,
        Analysis = dream.Analysis,
        CreatedAt = dream.CreatedAt,
        UpdatedAt = dream.UpdatedAt
    };
}
