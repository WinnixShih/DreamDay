using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace DreamJournal.Tests.Controllers;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove real PostgreSQL DbContext
            services.RemoveAll<DbContextOptions<DreamDbContext>>();
            services.RemoveAll<DreamDbContext>();

            // Add InMemory DbContext
            services.AddDbContext<DreamDbContext>(opts =>
                opts.UseInMemoryDatabase(_dbName));

            // Replace IAnthropicService with mock
            services.RemoveAll<IAnthropicService>();
            services.AddScoped<IAnthropicService>(_ =>
            {
                var mock = Substitute.For<IAnthropicService>();
                mock.AnalyzeDreamAsync(Arg.Any<Dream>()).Returns("Mock analysis");
                mock.GenerateTagsAsync(Arg.Any<string>(), Arg.Any<string>()).Returns(new[] { "tag1", "tag2" });
                return mock;
            });
        });

        builder.UseEnvironment("Test");
    }
}

public class DreamsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public DreamsControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private CreateDreamRequest BuildValidRequest(string title = "Test Dream") => new()
    {
        Title = title,
        Content = "A detailed dream about testing",
        DreamDate = new DateOnly(2024, 4, 20),
        Emotion = DreamEmotion.Happy,
        DreamType = DreamType.Normal
    };

    [Fact]
    public async Task GetAll_ReturnsOkWithArray()
    {
        // Act
        var response = await _client.GetAsync("/api/dreams");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        var dreams = JsonSerializer.Deserialize<List<DreamResponse>>(content, _jsonOptions);
        Assert.NotNull(dreams);
        Assert.IsType<List<DreamResponse>>(dreams);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOk()
    {
        // Arrange — create a dream first
        var createRequest = BuildValidRequest("Controller Test Dream");
        var createResponse = await _client.PostAsJsonAsync("/api/dreams", createRequest);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = JsonSerializer.Deserialize<DreamResponse>(
            await createResponse.Content.ReadAsStringAsync(), _jsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/api/dreams/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        var dream = JsonSerializer.Deserialize<DreamResponse>(content, _jsonOptions);
        Assert.NotNull(dream);
        Assert.Equal(created.Id, dream.Id);
        Assert.Equal("Controller Test Dream", dream.Title);
    }

    [Fact]
    public async Task GetById_NonExistingId_Returns404()
    {
        // Act
        var response = await _client.GetAsync("/api/dreams/doesnotexist");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithLocationHeader()
    {
        // Arrange
        var request = BuildValidRequest("New Dream via HTTP");

        // Act
        var response = await _client.PostAsJsonAsync("/api/dreams", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        // Location header should be present
        Assert.NotNull(response.Headers.Location);

        var content = await response.Content.ReadAsStringAsync();
        var dream = JsonSerializer.Deserialize<DreamResponse>(content, _jsonOptions);
        Assert.NotNull(dream);
        Assert.NotEmpty(dream.Id);
        Assert.Equal("New Dream via HTTP", dream.Title);
        Assert.Equal("A detailed dream about testing", dream.Content);
    }
}
