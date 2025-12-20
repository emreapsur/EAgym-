using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminAppointmentsController : Controller
{
    [HttpGet("/Admin/Appointments")]
    public IActionResult Index() => View("~/Views/Admin/Appointments/Index.cshtml");

    [HttpGet("/Admin/Appointments/Details/{id?}")]
    public IActionResult Details(int? id) => View("~/Views/Admin/Appointments/Details.cshtml");

    [HttpGet("/Admin/Appointments/Approve/{id?}")]
    public IActionResult Approve(int? id) => View("~/Views/Admin/Appointments/Approve.cshtml");

    [HttpGet("/Admin/Appointments/Reject/{id?}")]
    public IActionResult Reject(int? id) => View("~/Views/Admin/Appointments/Reject.cshtml");
}
