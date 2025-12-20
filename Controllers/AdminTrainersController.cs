using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminTrainersController : Controller
{
    [HttpGet("/Admin/Trainers")]
    public IActionResult Index() => View("~/Views/Admin/Trainers/Index.cshtml");

    [HttpGet("/Admin/Trainers/Create")]
    public IActionResult Create() => View("~/Views/Admin/Trainers/Create.cshtml");

    [HttpGet("/Admin/Trainers/Edit/{id?}")]
    public IActionResult Edit(int? id) => View("~/Views/Admin/Trainers/Edit.cshtml");

    [HttpGet("/Admin/Trainers/Delete/{id?}")]
    public IActionResult Delete(int? id) => View("~/Views/Admin/Trainers/Delete.cshtml");
}
