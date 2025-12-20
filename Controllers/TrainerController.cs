using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerController : Controller
    {
        public IActionResult Dashboard() => View();
    }
}
