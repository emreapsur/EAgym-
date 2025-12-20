using EAGymMvcFrontend.Models;
using EAGymMvcFrontend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Member")]
public class MemberAIController : Controller
{
    private readonly IAiRecommendationService _ai;

    public MemberAIController(IAiRecommendationService ai)
    {
        _ai = ai;
    }

    // Sayfa
    [HttpGet("/Member/AI")]
    public IActionResult Index() => View("~/Views/Member/AI/Index.cshtml");

    // JS fetch endpoint
    [HttpPost("/Member/AI/Recommend")]
    public IActionResult Recommend([FromBody] AiRecommendationRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _ai.Generate(req);
        return Ok(result);
    }
}
