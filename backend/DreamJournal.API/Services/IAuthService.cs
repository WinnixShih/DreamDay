using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<(AuthResponse Response, string RefreshToken)> LoginAsync(LoginRequest request);
    Task<(string AccessToken, string NewRefreshToken)> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
    Task<UserInfo?> GetUserInfoAsync(string shortId);
}
