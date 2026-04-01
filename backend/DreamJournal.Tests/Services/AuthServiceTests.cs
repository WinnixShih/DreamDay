using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace DreamJournal.Tests.Services;

public class AuthServiceTests
{
    private static DreamDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DreamDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new DreamDbContext(options);
    }

    private static IJwtService CreateMockJwtService(
        string accessToken = "fake-access-token",
        string refreshToken = "fake-refresh-token")
    {
        var jwtService = Substitute.For<IJwtService>();
        jwtService.GenerateAccessToken(Arg.Any<string>(), Arg.Any<string>())
            .Returns(accessToken);
        jwtService.GenerateRefreshToken().Returns(refreshToken);
        return jwtService;
    }

    private static AuthService CreateService(DreamDbContext db, IJwtService? jwtService = null)
    {
        jwtService ??= CreateMockJwtService();
        return new AuthService(db, jwtService);
    }

    // ─── RegisterAsync Tests ──────────────────────────────────────────────────

    [Fact]
    public async Task Register_ValidRequest_CreatesUserAndReturnsToken()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new RegisterRequest("user@example.com", "password123");

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("fake-access-token", result.Token);
        Assert.NotNull(result.User);
        Assert.Equal("user@example.com", result.User.Email);
        Assert.True(await db.Users.AnyAsync(u => u.Email == "user@example.com"));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new RegisterRequest("dup@example.com", "password123");
        await service.RegisterAsync(request);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(request));
    }

    [Fact]
    public async Task Register_PasswordTooShort_ThrowsArgumentException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new RegisterRequest("short@example.com", "1234567");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.RegisterAsync(request));
    }

    [Fact]
    public async Task Register_EmailStoredAsLowercase()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new RegisterRequest("UPPER@Example.COM", "password123");

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        var storedUser = await db.Users.FirstOrDefaultAsync(u => u.Email == "upper@example.com");
        Assert.NotNull(storedUser);
        Assert.Equal("upper@example.com", storedUser.Email);
        Assert.Equal("upper@example.com", result.User.Email);
    }

    // ─── LoginAsync Tests ─────────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        await service.RegisterAsync(new RegisterRequest("login@example.com", "password123"));

        // Act
        var (result, _) = await service.LoginAsync(new LoginRequest("login@example.com", "password123"));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("fake-access-token", result.Token);
        Assert.Equal("login@example.com", result.User.Email);
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        await service.RegisterAsync(new RegisterRequest("wrongpw@example.com", "password123"));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginRequest("wrongpw@example.com", "wrongpassword")));
    }

    [Fact]
    public async Task Login_NonExistentEmail_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginRequest("nobody@example.com", "password123")));
    }

    [Fact]
    public async Task Login_ReturnsRefreshToken()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        await service.RegisterAsync(new RegisterRequest("refresh@example.com", "password123"));

        // Act
        var (_, refreshToken) = await service.LoginAsync(new LoginRequest("refresh@example.com", "password123"));

        // Assert
        Assert.NotNull(refreshToken);
        Assert.NotEmpty(refreshToken);
        Assert.Equal("fake-refresh-token", refreshToken);
    }

    // ─── RefreshAsync Tests ───────────────────────────────────────────────────

    [Fact]
    public async Task Refresh_ValidToken_ReturnsNewAccessToken()
    {
        // Arrange
        using var db = CreateDbContext();
        var jwtService = CreateMockJwtService("initial-access", "initial-refresh");
        var service = CreateService(db, jwtService);
        await service.RegisterAsync(new RegisterRequest("refreshtest@example.com", "password123"));
        var (_, refreshToken) = await service.LoginAsync(new LoginRequest("refreshtest@example.com", "password123"));

        // Update mock to return new tokens on next call
        jwtService.GenerateAccessToken(Arg.Any<string>(), Arg.Any<string>()).Returns("new-access-token");
        jwtService.GenerateRefreshToken().Returns("new-refresh-token");

        // Act
        var (newAccessToken, newRefreshToken) = await service.RefreshAsync(refreshToken);

        // Assert
        Assert.Equal("new-access-token", newAccessToken);
        Assert.Equal("new-refresh-token", newRefreshToken);
    }

    [Fact]
    public async Task Refresh_ExpiredToken_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var user = new User { Email = "expired@example.com", PasswordHash = "hash" };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var expiredToken = new RefreshToken
        {
            UserId = user.Id,
            Token = "expired-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddDays(-1) // already expired
        };
        db.RefreshTokens.Add(expiredToken);
        await db.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.RefreshAsync("expired-refresh-token"));
    }

    [Fact]
    public async Task Refresh_RevokedToken_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var user = new User { Email = "revoked@example.com", PasswordHash = "hash" };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var revokedToken = new RefreshToken
        {
            UserId = user.Id,
            Token = "revoked-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddHours(-1) // already revoked
        };
        db.RefreshTokens.Add(revokedToken);
        await db.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.RefreshAsync("revoked-refresh-token"));
    }

    [Fact]
    public async Task Refresh_InvalidToken_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.RefreshAsync("token-that-does-not-exist"));
    }

    // ─── LogoutAsync Tests ────────────────────────────────────────────────────

    [Fact]
    public async Task Logout_ValidToken_RevokesToken()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        await service.RegisterAsync(new RegisterRequest("logout@example.com", "password123"));
        var (_, refreshToken) = await service.LoginAsync(new LoginRequest("logout@example.com", "password123"));

        // Act
        await service.LogoutAsync(refreshToken);

        // Assert
        var storedToken = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
        Assert.NotNull(storedToken);
        Assert.NotNull(storedToken.RevokedAt);
    }

    [Fact]
    public async Task Logout_NonExistentToken_DoesNotThrow()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act & Assert: should complete without throwing
        var ex = await Record.ExceptionAsync(() => service.LogoutAsync("nonexistent-token"));
        Assert.Null(ex);
    }
}
