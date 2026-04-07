using System.Security.Claims;
using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/dreams/{dreamId}/comments")]
public class CommentsController(ICommentService comments, IDreamService dreams) : ControllerBase
{
    private string? GetCurrentUserId() =>
        User.FindFirstValue("sub")
        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

    private string? GetCurrentUserDisplayName() =>
        User.FindFirstValue("email")
        ?? User.FindFirstValue(ClaimTypes.Email)
        ?? "匿名";

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CommentResponse>>> GetComments(string dreamId)
    {
        return Ok(await comments.GetByDreamAsync(dreamId));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<CommentResponse>> CreateComment(string dreamId, [FromBody] CommentRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var displayName = GetCurrentUserDisplayName();
        var comment = await comments.CreateAsync(dreamId, userId, displayName, request.Content);
        return CreatedAtAction(nameof(GetComments), new { dreamId }, comment);
    }
}

[ApiController]
[Route("api/comments")]
public class CommentDeleteController(ICommentService comments) : ControllerBase
{
    private string? GetCurrentUserId() =>
        User.FindFirstValue("sub")
        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpDelete("{commentId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(Guid commentId)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var deleted = await comments.DeleteAsync(commentId, userId);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
