using System.Threading.Tasks;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EAGymMvcFrontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly UserManager<ApplicationUser> _users;

        public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users)
        {
            _signIn = signIn;
            _users = users;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
            => View(new EAGymMvcFrontend.Models.LoginViewModel());

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(EAGymMvcFrontend.Models.LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _users.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı.");
                return View(model);
            }

            // Role enum -> string roleName
            var expectedRole = (model.Role == LoginRole.Trainer) ? "Trainer" : "Member";

            // Admin ayrı sayfadan girebilir ama burada da engellemeyelim
            var isAdmin = await _users.IsInRoleAsync(user, "Admin");
            var isExpected = await _users.IsInRoleAsync(user, expectedRole);

            if (!isAdmin && !isExpected)
            {
                ModelState.AddModelError("", "Seçilen rol ile kullanıcı rolü uyuşmuyor.");
                return View(model);
            }

            var result = await _signIn.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(model);
            }

            if (isAdmin) return RedirectToAction("Index", "Admin");
            if (await _users.IsInRoleAsync(user, "Trainer")) return RedirectToAction("Dashboard", "Trainer");
            return RedirectToAction("Dashboard", "Member");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
            => View(new EAGymMvcFrontend.Models.RegisterViewModel());

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(EAGymMvcFrontend.Models.RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var roleName = (model.Role == LoginRole.Trainer) ? "Trainer" : "Member";

            var user = new ApplicationUser
            {
                FullName = (model.FirstName + " " + model.LastName).Trim(),
                UserType = roleName,
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var created = await _users.CreateAsync(user, model.Password);
            if (!created.Succeeded)
            {
                foreach (var e in created.Errors)
                    ModelState.AddModelError("", e.Description);

                return View(model);
            }

            await _users.AddToRoleAsync(user, roleName);
            await _signIn.SignInAsync(user, isPersistent: false);

            return roleName == "Trainer"
                ? RedirectToAction("Dashboard", "Trainer")
                : RedirectToAction("Dashboard", "Member");
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            TempData["Toast"] = "Şifre sıfırlama bağlantısı gönderildi (demo).";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }
}
