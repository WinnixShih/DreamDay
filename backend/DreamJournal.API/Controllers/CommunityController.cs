using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/community")]
public class CommunityController : ControllerBase
{
    private readonly ICommunityService _community;

    public CommunityController(ICommunityService community)
    {
        _community = community;
    }

    [HttpGet("insights")]
    public async Task<ActionResult<CommunityInsightsResponse>> GetInsights()
    {
        return Ok(await _community.GetInsightsAsync());
    }
}
