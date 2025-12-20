using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Member")]
public class MemberAppointmentsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public MemberAppointmentsController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    // ✅ Create ekranındaki antrenör dropdown'u için trainer listesini yükler
    private async Task LoadTrainersAsync()
    {
        var trainers = await _users.GetUsersInRoleAsync("Trainer");

        ViewBag.Trainers = trainers
            .OrderBy(t => t.FullName ?? t.Email)
            .ThenBy(t => t.Email)
            .ToList();
    }

    // GET: /Member/Appointments
    [HttpGet("/Member/Appointments")]
    public async Task<IActionResult> Index()
    {
        var memberId = _users.GetUserId(User)!;

        var list = await _db.Appointments
            .Where(a => a.MemberId == memberId)
            .OrderByDescending(a => a.StartAt)
            .ToListAsync();

        // Trainer adını/emailini göstermek için lookup hazırlayalım
        var trainerIds = list.Select(x => x.TrainerId).Where(x => x != null).Distinct().ToList();
        var trainers = await _users.Users
            .Where(u => trainerIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FullName, u.Email })
            .ToListAsync();

        ViewBag.TrainerLookup = trainers.ToDictionary(x => x.Id, x => $"{x.FullName} ({x.Email})");

        return View("~/Views/Member/Appointments/Index.cshtml", list);
    }

    // GET: /Member/Appointments/Create
    [HttpGet("/Member/Appointments/Create")]
    public async Task<IActionResult> Create()
    {
        // ✅ Trainer dropdown'u dolsun diye
        await LoadTrainersAsync();
        return View("~/Views/Member/Appointments/Create.cshtml", new CreateAppointmentViewModel());
    }

    // POST: /Member/Appointments/Create
    [HttpPost("/Member/Appointments/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAppointmentViewModel model)
    {
        var memberId = _users.GetUserId(User)!;

        if (!ModelState.IsValid)
        {
            await LoadTrainersAsync();
            return View("~/Views/Member/Appointments/Create.cshtml", model);
        }

        // Trainer gerçekten var mı ve Trainer rolünde mi?
        var trainer = await _users.FindByIdAsync(model.TrainerId);
        if (trainer == null || !await _users.IsInRoleAsync(trainer, "Trainer"))
        {
            ModelState.AddModelError(nameof(model.TrainerId), "Seçilen antrenör bulunamadı.");
            await LoadTrainersAsync();
            return View("~/Views/Member/Appointments/Create.cshtml", model);
        }

        var start = model.StartAt;
        var end = start.AddMinutes(model.DurationMinutes);

        // Trainer'ın ONAYLI randevularıyla çakışma kontrolü
        var trainerConflict = await _db.Appointments.AnyAsync(a =>
            a.TrainerId == model.TrainerId &&
            a.Status == AppointmentStatus.Approved &&
            a.StartAt < end &&
            start < a.StartAt.AddMinutes(a.DurationMinutes)
        );

        if (trainerConflict)
        {
            ModelState.AddModelError(nameof(model.StartAt),
                "Bu antrenör seçilen saat aralığında dolu. Lütfen başka saat seçin.");
            await LoadTrainersAsync();
            return View("~/Views/Member/Appointments/Create.cshtml", model);
        }

        // Üyenin kendi randevularıyla çakışma kontrolü (Pending + Approved)
        var memberConflict = await _db.Appointments.AnyAsync(a =>
            a.MemberId == memberId &&
            (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved) &&
            a.StartAt < end &&
            start < a.StartAt.AddMinutes(a.DurationMinutes)
        );

        if (memberConflict)
        {
            ModelState.AddModelError(nameof(model.StartAt),
                "Bu saat aralığında başka bir randevun var. Lütfen farklı bir saat seçin.");
            await LoadTrainersAsync();
            return View("~/Views/Member/Appointments/Create.cshtml", model);
        }

        var appt = new Appointment
        {
            MemberId = memberId,
            TrainerId = model.TrainerId,
            StartAt = model.StartAt,
            DurationMinutes = model.DurationMinutes,
            ServiceName = model.ServiceName,
            Status = AppointmentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();

        TempData["Toast"] = "Randevu talebi gönderildi (Bekleyen).";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Member/Appointments/Details/{id:int}
    [HttpGet("/Member/Appointments/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var memberId = _users.GetUserId(User)!;

        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.MemberId == memberId);
        if (appt == null) return NotFound();

        return View("~/Views/Member/Appointments/Details.cshtml", appt);
    }

    // GET: /Member/Appointments/Cancel/{id:int}
    [HttpGet("/Member/Appointments/Cancel/{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var memberId = _users.GetUserId(User)!;

        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.MemberId == memberId);
        if (appt == null) return NotFound();

        return View("~/Views/Member/Appointments/Cancel.cshtml", appt);
    }

    // POST: /Member/Appointments/Cancel/{id:int}
    [HttpPost("/Member/Appointments/Cancel/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var memberId = _users.GetUserId(User)!;

        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.MemberId == memberId);
        if (appt == null) return NotFound();

        // Sadece bekleyen veya onaylı iptal edilsin
        if (appt.Status != AppointmentStatus.Pending && appt.Status != AppointmentStatus.Approved)
        {
            TempData["Toast"] = "Bu randevu iptal edilemez.";
            return RedirectToAction(nameof(Index));
        }

        appt.Status = AppointmentStatus.Cancelled;
        await _db.SaveChangesAsync();

        TempData["Toast"] = "Randevu iptal edildi.";
        return RedirectToAction(nameof(Index));
    }
}
