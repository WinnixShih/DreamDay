using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DreamJournal.API.Data;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DreamJournal.Tests.Controllers;

/// <summary>沒有 Gemini key 時，使用真正的 GeminiService 驗證各項功能。</summary>
public class NoAiKeyTests : IDisposable
{
    private readonly TestWebApplicationFactory _baseFactory = new();
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public NoAiKeyTests()
    {
        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?> { ["Gemini:ApiKey"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAiService>();
                services.AddScoped<IAiService, GeminiService>();
            });
        });
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization = new("Test", "anything");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DreamDbContext>();
        db.Users.Add(new User { ShortId = TestAuthHandler.TestUserShortId, Email = "t@example.com", PasswordHash = "x" });
        db.SaveChanges();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    private async Task<string> CreateDreamAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/dreams", new
        {
            title = "t",
            content = "c",
            dreamDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()!;
    }

    private static async Task AssertAiUnavailableAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("AI_UNAVAILABLE", body.GetProperty("error_code").GetString());
    }

    [Fact]
    public async Task Features_ReportsAiDisabled()
    {
        var body = await _client.GetFromJsonAsync<JsonElement>("/api/features");
        Assert.False(body.GetProperty("aiAnalysis").GetBoolean());
    }

    [Fact]
    public async Task CreateListAndShare_StillWork()
    {
        var id = await CreateDreamAsync();

        var list = await _client.GetFromJsonAsync<JsonElement>("/api/dreams");
        Assert.Equal(1, list.GetArrayLength());

        var share = await _client.PostAsync($"/api/dreams/{id}/share", null);
        Assert.Equal(HttpStatusCode.OK, share.StatusCode);
        var dream = await share.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(dream.GetProperty("isPublic").GetBoolean());
    }

    [Fact]
    public async Task Analyze_Returns503()
    {
        var id = await CreateDreamAsync();
        await AssertAiUnavailableAsync(await _client.PostAsync($"/api/dreams/{id}/analyze", null));
    }

    [Fact]
    public async Task PatternAnalysis_Returns503()
    {
        for (var i = 0; i < 3; i++) await CreateDreamAsync();
        await AssertAiUnavailableAsync(await _client.PostAsJsonAsync("/api/dreams/pattern-analysis", new { days = 30 }));
    }
}
