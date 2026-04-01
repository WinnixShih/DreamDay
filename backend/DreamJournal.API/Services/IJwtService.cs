namespace DreamJournal.API.Services;

public interface IJwtService
{
    string GenerateAccessToken(string userId, string email);
    string GenerateRefreshToken();
}
