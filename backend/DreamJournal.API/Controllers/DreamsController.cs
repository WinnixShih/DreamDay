using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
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

    [HttpGet]
    public async Task<ActionResult<List<DreamResponse>>> GetAll()
    {
        return Ok(await _dreams.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DreamResponse>> GetById(string id)
    {
        var dream = await _dreams.GetByIdAsync(id);
        return dream is null ? NotFound() : Ok(dream);
    }

    [HttpPost]
    public async Task<ActionResult<DreamResponse>> Create([FromBody] CreateDreamRequest request)
    {
        var dream = await _dreams.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = dream.Id }, dream);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DreamResponse>> Update(string id, [FromBody] UpdateDreamRequest request)
    {
        var dream = await _dreams.UpdateAsync(id, request);
        return dream is null ? NotFound() : Ok(dream);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _dreams.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/analyze")]
    public async Task<ActionResult<DreamResponse>> Analyze(string id)
    {
        var dream = await _dreams.AnalyzeAsync(id);
        return dream is null ? NotFound() : Ok(dream);
    }

    [HttpGet("public")]
    public async Task<ActionResult<List<PublicDreamResponse>>> GetPublic([FromQuery] string? tag = null)
    {
        return Ok(await _dreams.GetPublicDreamsAsync(tag));
    }

    [HttpPost("{id}/share")]
    public async Task<ActionResult<DreamResponse>> Share(string id)
    {
        var dream = await _dreams.ShareDreamAsync(id);
        return dream is null ? NotFound() : Ok(dream);
    }

    [HttpPost("{id}/resonate")]
    public async Task<ActionResult<PublicDreamResponse>> Resonate(string id)
    {
        var dream = await _dreams.ResonateDreamAsync(id);
        return dream is null ? NotFound() : Ok(dream);
    }

    [HttpGet("{id}/similar")]
    public async Task<ActionResult<List<PublicDreamResponse>>> GetSimilar(string id)
    {
        return Ok(await _dreams.GetSimilarDreamsAsync(id));
    }
}
