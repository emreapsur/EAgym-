using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Trainer")]

public class TrainerAvailabilityController : Controller
{
    [HttpGet("/Trainer/Availability")]
    public IActionResult Index() => View("~/Views/Trainer/Availability/Index.cshtml");
}
