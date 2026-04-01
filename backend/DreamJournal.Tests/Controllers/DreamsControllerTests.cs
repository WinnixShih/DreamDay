using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace DreamJournal.Tests.Controllers;

/// <summary>
/// Test authentication handler that authenticates any request with a "Test" scheme
/// and injects a fixed userId claim ("sub" = TestUserShortId).
/// </summary>
public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string TestUserShortId = "testUsr1";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim("sub", TestUserShortId),
            new Claim(ClaimTypes.NameIdentifier, TestUserShortId),
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "Test");
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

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

            // Replace JWT authentication with test scheme that auto-authenticates
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });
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
        // All authenticated requests use "Test" scheme token
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test", "anything");
    }

    /// <summary>Seed the test user into the InMemory DB so CreateAsync can resolve UserId.</summary>
    private async Task EnsureTestUserExistsAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DreamDbContext>();
        if (!await db.Users.AnyAsync(u => u.ShortId == TestAuthHandler.TestUserShortId))
        {
            db.Users.Add(new User
            {
                ShortId = TestAuthHandler.TestUserShortId,
                Email = "controller-test@example.com",
                PasswordHash = "hash"
            });
            await db.SaveChangesAsync();
        }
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
        // Arrange
        await EnsureTestUserExistsAsync();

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
        await EnsureTestUserExistsAsync();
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
        // Arrange
        await EnsureTestUserExistsAsync();

        // Act
        var response = await _client.GetAsync("/api/dreams/doesnotexist");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithLocationHeader()
    {
        // Arrange
        await EnsureTestUserExistsAsync();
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
