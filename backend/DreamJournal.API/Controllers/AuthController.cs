using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, IWebHostEnvironment env) : ControllerBase
{
    private const string RefreshTokenCookie = "refreshToken";
    private bool IsDevEnvironment => env.IsDevelopment();

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await authService.RegisterAsync(request);
            return StatusCode(201, result);
        }
        catch (InvalidOperationException ex) when (ex.Message == "EMAIL_EXISTS")
        {
            return Conflict(new { error = "Email already registered" });
        }
        catch (ArgumentException ex) when (ex.Message == "PASSWORD_TOO_SHORT")
        {
            return BadRequest(new { error = "Password must be at least 8 characters" });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var (result, refreshTokenValue) = await authService.LoginAsync(request);

            Response.Cookies.Append(RefreshTokenCookie, refreshTokenValue, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Secure = !IsDevEnvironment
            });

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { error = "Invalid email or password" });
        }
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies[RefreshTokenCookie];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { error = "No refresh token" });

        try
        {
            var (newAccessToken, newRefreshToken) = await authService.RefreshAsync(refreshToken);

            Response.Cookies.Append(RefreshTokenCookie, newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Secure = !IsDevEnvironment
            });

            return Ok(new { token = newAccessToken });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { error = "Invalid or expired refresh token" });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies[RefreshTokenCookie];
        if (!string.IsNullOrEmpty(refreshToken))
            await authService.LogoutAsync(refreshToken);

        Response.Cookies.Delete(RefreshTokenCookie);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (userId == null) return Unauthorized();

        var userInfo = await authService.GetUserInfoAsync(userId);
        if (userInfo == null) return NotFound();

        return Ok(userInfo);
    }
}
