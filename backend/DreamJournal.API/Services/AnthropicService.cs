using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;

namespace DreamJournal.API.Services;

public class AnthropicService : IAnthropicService
{
    private readonly string _apiKey;

    private static readonly Dictionary<DreamEmotion, string> EmotionLabels = new()
    {
        { DreamEmotion.Happy,    "快樂" },
        { DreamEmotion.Peaceful, "平靜" },
        { DreamEmotion.Anxious,  "焦慮" },
        { DreamEmotion.Fearful,  "恐懼" },
        { DreamEmotion.Excited,  "興奮" },
        { DreamEmotion.Neutral,  "中性" }
    };

    private static readonly Dictionary<DreamType, string> TypeLabels = new()
    {
        { DreamType.Normal,     "普通夢境" },
        { DreamType.Nightmare,  "惡夢" },
        { DreamType.LucidDream, "清醒夢" }
    };

    public AnthropicService(IConfiguration config)
    {
        _apiKey = config["Anthropic:ApiKey"] ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured.");
    }

    public async Task<string> AnalyzeDreamAsync(Dream dream)
    {
        var emotionZh = EmotionLabels.GetValueOrDefault(dream.Emotion, dream.Emotion.ToString());
        var typeZh = TypeLabels.GetValueOrDefault(dream.DreamType, dream.DreamType.ToString());

        var prompt = $"""
            你是一位夢境分析師，請分析以下夢境內容：

            夢境標題：{dream.Title}
            做夢日期：{dream.DreamDate:yyyy-MM-dd}
            情緒狀態：{emotionZh}
            夢境類型：{typeZh}
            夢境內容：{dream.Content}

            請從以下幾個角度分析：
            1. 主要主題與象徵
            2. 情緒解讀
            3. 潛在的心理意義
            4. 給做夢者的建議

            請用繁體中文回答，語氣溫和且具有洞察力。
            """;

        var client = new AnthropicClient(_apiKey);
        var parameters = new MessageParameters
        {
            Messages = new List<Message> { new Message(RoleType.User, prompt) },
            MaxTokens = 1500,
            Model = "claude-sonnet-4-20250514",
            Stream = false
        };

        var result = await client.Messages.GetClaudeMessageAsync(parameters);
        return ((TextContent)result.Content[0]).Text;
    }

    public async Task<string[]> GenerateTagsAsync(string title, string content)
    {
        var prompt = $"""
            請從以下夢境內容萃取 3–5 個核心主題關鍵字，用繁體中文，單詞形式（如：飛行、追逐、家人），以逗號分隔回傳，不要其他文字。
            夢境標題：{title}
            夢境內容：{content}
            """;

        try
        {
            var client = new AnthropicClient(_apiKey);
            var parameters = new MessageParameters
            {
                Messages = new List<Message> { new Message(RoleType.User, prompt) },
                MaxTokens = 100,
                Model = "claude-sonnet-4-20250514",
                Stream = false
            };

            var result = await client.Messages.GetClaudeMessageAsync(parameters);
            var raw = ((TextContent)result.Content[0]).Text;

            return raw
                .Split(new[] { '，', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Take(5)
                .ToArray();
        }
        catch
        {
            return [];
        }
    }

    public async Task<PatternAnalysisResponse> AnalyzePatternsAsync(List<Dream> dreams)
    {
        // 彙整夢境內容（每筆截斷到 500 字，避免 token 超限）
        var dreamSummaries = dreams.Select((d, i) =>
            $"夢境{i + 1}（{d.DreamDate:yyyy-MM-dd}，{EmotionLabels.GetValueOrDefault(d.Emotion, d.Emotion.ToString())}）：{d.Title}\n{d.Content[..Math.Min(d.Content.Length, 500)]}");

        var dreamText = string.Join("\n\n---\n\n", dreamSummaries);

        var prompt = $"""
            你是一位夢境模式分析師。以下是用戶最近 {dreams.Count} 個夢境記錄，請分析其中重複出現的主題與模式。

            {dreamText}

            請用 JSON 格式回答，結構如下（只回傳 JSON，不要其他文字）：
            {{
              "themes": [
                {{ "name": "主題名稱", "count": 出現次數, "description": "簡短說明（20字內）" }}
              ],
              "emotionTrend": "情緒趨勢的文字描述（50字內）",
              "insight": "綜合洞察（60字內，語氣溫和且具洞察力）"
            }}

            themes 最多 5 個，按出現次數由多到少排序。
            """;

        var client = new AnthropicClient(_apiKey);
        var parameters = new MessageParameters
        {
            Messages = new List<Message> { new Message(RoleType.User, prompt) },
            MaxTokens = 2000,
            Model = AnthropicModels.Claude3Haiku,
        };
        var response = await client.Messages.GetClaudeMessageAsync(parameters);
        var json = ((TextContent)response.Content[0]).Text.Trim();

        // 解析 JSON（Claude 可能包 ```json ... ``` 需清理）
        if (json.StartsWith("```"))
            json = string.Join('\n', json.Split('\n').Skip(1).SkipLast(1));

        var parsed = System.Text.Json.JsonSerializer.Deserialize<PatternAnalysisJsonResult>(json,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return new PatternAnalysisResponse
        {
            Themes = parsed?.Themes?.Select(t => new PatternTheme
            {
                Name = t.Name ?? string.Empty,
                Count = t.Count,
                Description = t.Description ?? string.Empty
            }).ToList() ?? [],
            EmotionTrend = parsed?.EmotionTrend ?? string.Empty,
            Insight = parsed?.Insight ?? string.Empty,
            DreamCount = dreams.Count,
            AnalyzedAt = DateTime.UtcNow
        };
    }

    // 內部用於解析 Claude JSON 回應的 POCO
    private class PatternAnalysisJsonResult
    {
        public List<PatternThemeJson>? Themes { get; set; }
        public string? EmotionTrend { get; set; }
        public string? Insight { get; set; }
    }
    private class PatternThemeJson
    {
        public string? Name { get; set; }
        public int Count { get; set; }
        public string? Description { get; set; }
    }
}
