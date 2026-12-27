using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace DreamJournal.Tests.Services;

public class GeminiServiceTests
{
    private static GeminiService CreateService(string? apiKey)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Gemini:ApiKey"] = apiKey })
            .Build();
        return new GeminiService(config, Substitute.For<IHttpClientFactory>());
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("  ", false)]
    [InlineData("some-key", true)]
    public void IsAvailable_DependsOnApiKey(string? apiKey, bool expected) =>
        Assert.Equal(expected, CreateService(apiKey).IsAvailable);

    [Fact]
    public async Task WithoutApiKey_AnalysisThrowsAiUnavailable()
    {
        var service = CreateService("");

        await Assert.ThrowsAsync<AiUnavailableException>(() => service.AnalyzeDreamAsync(new Dream()));
        await Assert.ThrowsAsync<AiUnavailableException>(() => service.AnalyzePatternsAsync([]));
    }

    [Fact]
    public async Task WithoutApiKey_GenerateTagsReturnsEmpty() =>
        Assert.Empty(await CreateService("").GenerateTagsAsync("title", "content"));
}
