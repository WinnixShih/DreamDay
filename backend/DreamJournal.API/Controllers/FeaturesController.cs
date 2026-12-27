using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/features")]
public class FeaturesController(IAiService ai) : ControllerBase
{
    [HttpGet]
    public ActionResult<FeaturesResponse> Get() => Ok(new FeaturesResponse(ai.IsAvailable));
}
