using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Trainer")]
public class TrainerAppointmentsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public TrainerAppointmentsController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    // GET: /Trainer/Appointments
    [HttpGet("/Trainer/Appointments")]
    public async Task<IActionResult> Index(string? status = null)
    {
        var trainerId = _users.GetUserId(User)!;

        var q = _db.Appointments.Where(a => a.TrainerId == trainerId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<AppointmentStatus>(status, true, out var st))
            q = q.Where(a => a.Status == st);

        var list = await q
            .OrderBy(a => a.Status == AppointmentStatus.Pending ? 0 : 1)
            .ThenByDescending(a => a.StartAt)
            .ToListAsync();

        // Üye e-postalarını göstermek için:
        var memberIds = list.Select(x => x.MemberId).Distinct().ToList();
        var members = await _users.Users
            .Where(u => memberIds.Contains(u.Id))
            .Select(u => new { u.Id, u.Email, u.FullName })
            .ToListAsync();

        ViewBag.MemberLookup = members.ToDictionary(x => x.Id, x => $"{x.FullName} ({x.Email})");

        return View("~/Views/Trainer/Appointments/Index.cshtml", list);
    }

    // POST: /Trainer/Appointments/Approve/5
    [HttpPost("/Trainer/Appointments/Approve/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var trainerId = _users.GetUserId(User)!;

        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.TrainerId == trainerId);
        if (appt == null) return NotFound();

        if (appt.Status != AppointmentStatus.Pending)
        {
            TempData["Toast"] = "Bu randevu zaten işlenmiş.";
            return RedirectToAction(nameof(Index));
        }

        // Onaylanacak randevu ile çakışan ONAYLI randevu var mı?
        var conflict = await _db.Appointments.AnyAsync(a =>
            a.TrainerId == trainerId &&
            a.Id != appt.Id &&
            a.Status == AppointmentStatus.Approved &&
            a.StartAt < appt.StartAt.AddMinutes(appt.DurationMinutes) &&
            appt.StartAt < a.StartAt.AddMinutes(a.DurationMinutes)
        );

        if (conflict)
        {
            TempData["Toast"] = "Çakışma var: bu saat aralığında onaylı başka randevun bulunuyor.";
            return RedirectToAction(nameof(Index));
        }

        appt.Status = AppointmentStatus.Approved;
        await _db.SaveChangesAsync();

        TempData["Toast"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Trainer/Appointments/Reject/5
    [HttpPost("/Trainer/Appointments/Reject/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var trainerId = _users.GetUserId(User)!;

        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.TrainerId == trainerId);
        if (appt == null) return NotFound();

        if (appt.Status != AppointmentStatus.Pending)
        {
            TempData["Toast"] = "Bu randevu zaten işlenmiş.";
            return RedirectToAction(nameof(Index));
        }

        appt.Status = AppointmentStatus.Rejected;
        await _db.SaveChangesAsync();

        TempData["Toast"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Index));
    }
}
