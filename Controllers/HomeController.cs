using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> Services()
    {
        var services = await _db.Services
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(services);
    }


    // /Home/Trainers -> sadece gerçek Trainer rolündeki kullanıcılar
    [HttpGet]
    public async Task<IActionResult> Trainers()
    {
        // Trainer rolünü bul
        var trainerRoleId = await _db.Roles
            .Where(r => r.NormalizedName == "TRAINER")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(trainerRoleId))
            return View(new List<ApplicationUser>());

        // Trainer rolündeki kullanıcıların id'leri
        var trainerIds = await _db.UserRoles
            .Where(ur => ur.RoleId == trainerRoleId)
            .Select(ur => ur.UserId)
            .ToListAsync();

        // Kullanıcı kayıtları
        var trainers = await _db.Users
            .Where(u => trainerIds.Contains(u.Id))
            .OrderBy(u => u.FullName)
            .ToListAsync();

        return View(trainers); // Views/Home/Trainers.cshtml -> @model List<ApplicationUser>
    }
}
