using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EAGymMvcFrontend.Models;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminTrainersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminTrainersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("/Admin/Trainers")]
    public async Task<IActionResult> Index()
    {
        var trainers = await _userManager.GetUsersInRoleAsync("Trainer");
        return View("~/Views/Admin/Trainers/Index.cshtml", trainers);
    }

    [HttpGet("/Admin/Trainers/Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (!await _userManager.IsInRoleAsync(user, "Trainer"))
            return Forbid();

        return View("~/Views/Admin/Trainers/Delete.cshtml", user);
    }

    [HttpPost("/Admin/Trainers/Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (!await _userManager.IsInRoleAsync(user, "Trainer"))
            return Forbid();

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            // Ayný sayfayý hatalarla döndür
            return View("~/Views/Admin/Trainers/Delete.cshtml", user);
        }

        return RedirectToAction(nameof(Index));
    }
}
