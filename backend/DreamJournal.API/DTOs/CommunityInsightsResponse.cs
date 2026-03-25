namespace DreamJournal.API.DTOs;

public class CommunityInsightsResponse
{
    public List<string> TopTags { get; set; } = [];
    public Dictionary<string, double> EmotionDistribution { get; set; } = [];
    public Dictionary<string, double> DreamTypeDistribution { get; set; } = [];
    public int TotalPublicDreams { get; set; }
}
