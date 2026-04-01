namespace DreamJournal.API.DTOs;

public record UserInfo(string Id, string Email);
public record AuthResponse(string Token, UserInfo User);
