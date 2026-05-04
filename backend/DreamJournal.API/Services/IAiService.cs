using DreamJournal.API.DTOs;
using DreamJournal.API.Models;

namespace DreamJournal.API.Services;

public interface IAiService
{
    Task<string> AnalyzeDreamAsync(Dream dream);
    Task<string[]> GenerateTagsAsync(string title, string content);
    Task<PatternAnalysisResponse> AnalyzePatternsAsync(List<Dream> dreams);
}
