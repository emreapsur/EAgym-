using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminServicesController : Controller
{
    [HttpGet("/Admin/Services")]
    public IActionResult Index() => View("~/Views/Admin/Services/Index.cshtml");

    [HttpGet("/Admin/Services/Create")]
    public IActionResult Create() => View("~/Views/Admin/Services/Create.cshtml");

    [HttpGet("/Admin/Services/Edit/{id?}")]
    public IActionResult Edit(int? id) => View("~/Views/Admin/Services/Edit.cshtml");

    [HttpGet("/Admin/Services/Delete/{id?}")]
    public IActionResult Delete(int? id) => View("~/Views/Admin/Services/Delete.cshtml");
}
