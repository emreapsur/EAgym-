using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers;

public class AdminController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _users;

    public AdminController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users)
    {
        _signIn = signIn;
        _users = users;
    }

    [HttpGet]
    public IActionResult Login() => View(new AdminLoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _users.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Kullanıcı bulunamadı.");
            return View(model);
        }

        if (!await _users.IsInRoleAsync(user, "Admin"))
        {
            ModelState.AddModelError("", "Bu hesap admin değil.");
            return View(model);
        }

        var result = await _signIn.PasswordSignInAsync(user, model.Password, isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Admin bilgisi hatalı.");
            return View(model);
        }

        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Index() => View();
}
