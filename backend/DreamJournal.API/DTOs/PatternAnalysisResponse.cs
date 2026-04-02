namespace DreamJournal.API.DTOs;

public class PatternAnalysisRequest
{
    public int Days { get; set; } = 30;
}

public class PatternAnalysisResponse
{
    public List<PatternTheme> Themes { get; set; } = [];
    public string EmotionTrend { get; set; } = string.Empty;
    public string Insight { get; set; } = string.Empty;
    public int DreamCount { get; set; }
    public DateTime AnalyzedAt { get; set; }
}

public class PatternTheme
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
    public string Description { get; set; } = string.Empty;
}
