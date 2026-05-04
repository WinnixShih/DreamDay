using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;

namespace DreamJournal.API.Services;

/// <summary>
/// Gemini implementation of <see cref="IAiService"/> using the public Generative
/// Language REST API (<c>v1beta</c>). 用 raw HttpClient 呼叫，避免引入額外 SDK 套件。
/// </summary>
public class GeminiService : IAiService
{
    private const string ApiBase = "https://generativelanguage.googleapis.com/v1beta";

    private readonly string _apiKey;
    private readonly string _model;
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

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

    public GeminiService(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        var apiKey = config["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Gemini:ApiKey is not configured.");
        _apiKey = apiKey;
        _model = config["Gemini:Model"] ?? "gemini-2.5-flash";
        _http = httpClientFactory.CreateClient(nameof(GeminiService));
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

        return await GenerateTextAsync(prompt, maxOutputTokens: 4000, thinkingBudget: 0);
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
            var raw = await GenerateTextAsync(prompt, maxOutputTokens: 100, thinkingBudget: 0);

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

        var prompt = $$"""
            你是一位夢境模式分析師。以下是用戶最近 {{dreams.Count}} 個夢境記錄，請分析其中重複出現的主題與模式。

            {{dreamText}}

            請用 JSON 格式回答，結構如下（只回傳 JSON，不要其他文字）：
            {
              "themes": [
                { "name": "主題名稱", "count": 出現次數, "description": "簡短說明（20字內）" }
              ],
              "emotionTrend": "情緒趨勢的文字描述（50字內）",
              "insight": "綜合洞察（60字內，語氣溫和且具洞察力）"
            }

            themes 最多 5 個，按出現次數由多到少排序。
            """;

        var json = (await GenerateTextAsync(prompt, maxOutputTokens: 4000, thinkingBudget: 0)).Trim();

        // 解析 JSON（Gemini 也可能包 ```json ... ``` 需清理）
        if (json.StartsWith("```"))
            json = string.Join('\n', json.Split('\n').Skip(1).SkipLast(1));

        var parsed = JsonSerializer.Deserialize<PatternAnalysisJsonResult>(json, JsonOptions);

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

    /// <summary>
    /// 呼叫 <c>generateContent</c> 並回傳第一個 candidate 的純文字。
    /// thinkingBudget 傳 0 可關閉 Gemini 2.5 系列預設啟用的 thinking，避免 token 預算被推理吃掉導致回答被截斷。
    /// </summary>
    private async Task<string> GenerateTextAsync(string prompt, int maxOutputTokens, int? thinkingBudget = null)
    {
        var url = $"{ApiBase}/models/{_model}:generateContent?key={_apiKey}";

        var requestBody = new GeminiGenerateRequest
        {
            Contents = new List<GeminiContent>
            {
                new() { Parts = new List<GeminiPart> { new() { Text = prompt } } }
            },
            GenerationConfig = new GeminiGenerationConfig
            {
                MaxOutputTokens = maxOutputTokens,
                ThinkingConfig = thinkingBudget.HasValue
                    ? new GeminiThinkingConfig { ThinkingBudget = thinkingBudget.Value }
                    : null
            }
        };

        using var response = await _http.PostAsJsonAsync(url, requestBody, JsonOptions);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<GeminiGenerateResponse>(JsonOptions)
            ?? throw new InvalidOperationException("Gemini returned an empty response body.");

        var text = payload.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
        if (string.IsNullOrEmpty(text))
            throw new InvalidOperationException("Gemini response did not contain any text content.");

        return text;
    }

    // ─── REST request/response shapes ────────────────────────────────────────

    private class GeminiGenerateRequest
    {
        [JsonPropertyName("contents")]
        public List<GeminiContent> Contents { get; set; } = [];

        [JsonPropertyName("generationConfig")]
        public GeminiGenerationConfig? GenerationConfig { get; set; }
    }

    private class GeminiContent
    {
        [JsonPropertyName("parts")]
        public List<GeminiPart> Parts { get; set; } = [];
    }

    private class GeminiPart
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    private class GeminiGenerationConfig
    {
        [JsonPropertyName("maxOutputTokens")]
        public int MaxOutputTokens { get; set; }

        [JsonPropertyName("thinkingConfig")]
        public GeminiThinkingConfig? ThinkingConfig { get; set; }
    }

    private class GeminiThinkingConfig
    {
        [JsonPropertyName("thinkingBudget")]
        public int ThinkingBudget { get; set; }
    }

    private class GeminiGenerateResponse
    {
        [JsonPropertyName("candidates")]
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    private class GeminiCandidate
    {
        [JsonPropertyName("content")]
        public GeminiContent? Content { get; set; }
    }

    // 內部用於解析 JSON 回應的 POCO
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
