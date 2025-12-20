using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminAppointmentsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminAppointmentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Admin/Appointments
    [HttpGet("/Admin/Appointments")]
    public async Task<IActionResult> Index()
    {
        var list = await _db.Appointments
            .OrderByDescending(a => a.StartAt)
            .ToListAsync();

        return View("~/Views/Admin/Appointments/Index.cshtml", list);
    }

    // GET: /Admin/Appointments/Details/5  (þimdilik basit)
    [HttpGet("/Admin/Appointments/Details/{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (appt == null) return NotFound();

        return View("~/Views/Admin/Appointments/Details.cshtml", appt);
    }

    // POST: /Admin/Appointments/Approve/5
    [HttpPost("/Admin/Appointments/Approve/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveConfirmed(int id)
    {
        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (appt == null) return NotFound();

        appt.Status = AppointmentStatus.Approved;
        appt.RejectionReason = null;
        appt.RejectionNote = null;

        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Appointments/Reject/5
    [HttpGet("/Admin/Appointments/Reject/{id}")]
    public async Task<IActionResult> Reject(int id)
    {
        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (appt == null) return NotFound();

        return View("~/Views/Admin/Appointments/Reject.cshtml", appt);
    }

    // POST: /Admin/Appointments/Reject/5
    [HttpPost("/Admin/Appointments/Reject/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectConfirmed(int id, string rejectionReason, string? rejectionNote)
    {
        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (appt == null) return NotFound();

        appt.Status = AppointmentStatus.Rejected;
        appt.RejectionReason = rejectionReason;
        appt.RejectionNote = rejectionNote;

        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
