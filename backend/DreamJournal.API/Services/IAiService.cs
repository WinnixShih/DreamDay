using DreamJournal.API.DTOs;
using DreamJournal.API.Models;

namespace DreamJournal.API.Services;

public interface IAiService
{
    /// <summary>AI 服務是否已設定金鑰而可使用。</summary>
    bool IsAvailable { get; }

    Task<string> AnalyzeDreamAsync(Dream dream);
    Task<string[]> GenerateTagsAsync(string title, string content);
    Task<PatternAnalysisResponse> AnalyzePatternsAsync(List<Dream> dreams);
}
