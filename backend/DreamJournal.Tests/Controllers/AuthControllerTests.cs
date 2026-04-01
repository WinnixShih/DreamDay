using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace DreamJournal.Tests.Controllers;

/// <summary>
/// WebApplicationFactory for Auth controller integration tests.
/// Uses real AuthService + JwtService with InMemory DB, and injects JWT config.
/// </summary>
public class AuthWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "test-secret-key-at-least-32-characters-long",
                ["Jwt:Issuer"] = "DreamJournal",
                ["Jwt:Audience"] = "DreamJournal-Users",
            });
        });

        builder.ConfigureServices(services =>
        {
            // Replace PostgreSQL DbContext with InMemory
            services.RemoveAll<DbContextOptions<DreamDbContext>>();
            services.RemoveAll<DreamDbContext>();
            services.AddDbContext<DreamDbContext>(opts =>
                opts.UseInMemoryDatabase(_dbName));

            // Replace IAnthropicService with mock (not needed for auth but required by DI)
            services.RemoveAll<IAnthropicService>();
            services.AddScoped<IAnthropicService>(_ =>
            {
                var mock = Substitute.For<IAnthropicService>();
                return mock;
            });
        });

        builder.UseEnvironment("Test");
    }
}

public class AuthControllerTests : IClassFixture<AuthWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public AuthControllerTests(AuthWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    // ─── POST /api/auth/register ──────────────────────────────────────────────

    [Fact]
    public async Task Register_ValidRequest_Returns201()
    {
        // Arrange
        var request = new { email = "newuser@example.com", password = "SecurePass1" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AuthResponse>(body, _jsonOptions);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("newuser@example.com", result.User.Email);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        // Arrange — register once first
        var request = new { email = "dup-ctrl@example.com", password = "SecurePass1" };
        await _client.PostAsJsonAsync("/api/auth/register", request);

        // Act — register again with same email
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Register_ShortPassword_Returns400()
    {
        // Arrange
        var request = new { email = "shortpw@example.com", password = "1234567" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ─── POST /api/auth/login ─────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_Returns200WithToken()
    {
        // Arrange — register first
        var email = "loginctrl@example.com";
        var password = "SecurePass1";
        await _client.PostAsJsonAsync("/api/auth/register", new { email, password });

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AuthResponse>(body, _jsonOptions);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        // Cookie should be set
        Assert.True(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Login_WrongCredentials_Returns401()
    {
        // Arrange
        var email = "wrongcreds@example.com";
        await _client.PostAsJsonAsync("/api/auth/register", new { email, password = "SecurePass1" });

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password = "WrongPassword" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ─── POST /api/auth/logout ────────────────────────────────────────────────

    [Fact]
    public async Task Logout_Returns204()
    {
        // Act — logout without any cookie (should still succeed)
        var response = await _client.PostAsync("/api/auth/logout", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
