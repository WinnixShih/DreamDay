using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Services;

public class AuthService(DreamDbContext db, IJwtService jwtService) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Email == request.Email.ToLowerInvariant()))
            throw new InvalidOperationException("EMAIL_EXISTS");

        if (request.Password.Length < 8)
            throw new ArgumentException("PASSWORD_TOO_SHORT");

        var user = new User
        {
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = jwtService.GenerateAccessToken(user.ShortId, user.Email);
        return new AuthResponse(token, new UserInfo(user.ShortId, user.Email));
    }

    public async Task<(AuthResponse Response, string RefreshToken)> LoginAsync(LoginRequest request)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("INVALID_CREDENTIALS");

        var accessToken = jwtService.GenerateAccessToken(user.ShortId, user.Email);

        var refreshTokenValue = jwtService.GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync();

        return (new AuthResponse(accessToken, new UserInfo(user.ShortId, user.Email)), refreshTokenValue);
    }

    public async Task<UserInfo?> GetUserInfoAsync(string shortId)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.ShortId == shortId);
        return user == null ? null : new UserInfo(user.ShortId, user.Email);
    }

    public async Task<(string AccessToken, string NewRefreshToken)> RefreshAsync(string refreshToken)
    {
        var storedToken = await db.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

        if (storedToken == null || storedToken.RevokedAt != null || storedToken.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("INVALID_REFRESH_TOKEN");

        // Rotate: revoke old, issue new
        storedToken.RevokedAt = DateTime.UtcNow;

        var newRefreshTokenValue = jwtService.GenerateRefreshToken();
        var newRefreshToken = new RefreshToken
        {
            UserId = storedToken.UserId,
            Token = newRefreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync();

        var accessToken = jwtService.GenerateAccessToken(storedToken.User.ShortId, storedToken.User.Email);
        return (accessToken, newRefreshTokenValue);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var storedToken = await db.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

        if (storedToken != null && storedToken.RevokedAt == null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
    }
}
