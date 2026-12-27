using System.Security.Claims;
using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/dreams")]
public class DreamsController : ControllerBase
{
    private readonly IDreamService _dreams;

    public DreamsController(IDreamService dreams)
    {
        _dreams = dreams;
    }

    // JWT "sub" claim contains the user's ShortId
    private string? GetCurrentUserId() =>
        User.FindFirstValue("sub")
        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<DreamResponse>>> GetAll()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        return Ok(await _dreams.GetAllAsync(userId));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<DreamResponse>> GetById(string id)
    {
        var userId = GetCurrentUserId();
        try
        {
            var dream = await _dreams.GetByIdAsync(id, userId);
            if (dream is null) return NotFound();
            return Ok(dream);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<DreamResponse>> Create([FromBody] CreateDreamRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        var dream = await _dreams.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = dream.Id }, dream);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<DreamResponse>> Update(string id, [FromBody] UpdateDreamRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var dream = await _dreams.UpdateAsync(id, request, userId);
            if (dream is null) return NotFound();
            return Ok(dream);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var deleted = await _dreams.DeleteAsync(id, userId);
            return deleted ? NoContent() : NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost("{id}/analyze")]
    [Authorize]
    public async Task<ActionResult<DreamResponse>> Analyze(string id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var dream = await _dreams.AnalyzeAsync(id, userId);
            if (dream is null) return NotFound();
            return Ok(dream);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (AiUnavailableException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ApiError("AI_UNAVAILABLE"));
        }
    }

    [HttpGet("stats")]
    [Authorize]
    public async Task<ActionResult<DreamStatsResponse>> GetStats([FromQuery] int days = 30)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        if (days < 1 || days > 365) days = 30;
        return Ok(await _dreams.GetStatsAsync(userId, days));
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public async Task<ActionResult<List<PublicDreamResponse>>> GetPublic([FromQuery] string? tag = null)
    {
        var currentUserId = GetCurrentUserId();
        return Ok(await _dreams.GetPublicDreamsAsync(tag, currentUserId));
    }

    [HttpPost("{id}/share")]
    [Authorize]
    public async Task<ActionResult<DreamResponse>> Share(string id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var dream = await _dreams.ShareDreamAsync(id, userId);
            if (dream is null) return NotFound();
            return Ok(dream);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost("{id}/resonate")]
    [Authorize]
    public async Task<ActionResult<PublicDreamResponse>> Resonate(string id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var dream = await _dreams.ResonateDreamAsync(id, userId);
            return dream is null ? NotFound() : Ok(dream);
        }
        catch (InvalidOperationException)
        {
            return Conflict(new ApiError("ALREADY_RESONATED"));
        }
    }

    [HttpDelete("{id}/resonate")]
    [Authorize]
    public async Task<ActionResult<PublicDreamResponse>> Unresonate(string id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var result = await _dreams.UnresonateDreamAsync(id, userId);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id}/similar")]
    [AllowAnonymous]
    public async Task<ActionResult<List<PublicDreamResponse>>> GetSimilar(string id)
    {
        return Ok(await _dreams.GetSimilarDreamsAsync(id));
    }

    [HttpPost("pattern-analysis")]
    [Authorize]
    public async Task<ActionResult<PatternAnalysisResponse>> AnalyzePatterns(
        [FromBody] PatternAnalysisRequest request)
    {
        if (request.Days is not (7 or 30 or 90)) request.Days = 30;
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        try
        {
            return Ok(await _dreams.AnalyzePatternsAsync(userId, request.Days));
        }
        catch (InvalidOperationException ex) when (ex.Message == "NOT_ENOUGH_DREAMS")
        {
            return BadRequest(new ApiError("NOT_ENOUGH_DREAMS"));
        }
        catch (AiUnavailableException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ApiError("AI_UNAVAILABLE"));
        }
    }
}
