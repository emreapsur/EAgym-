using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers;

[Authorize(Roles = "Admin")]
public class AdminServicesController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminServicesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Admin/Services
    [HttpGet("/Admin/Services")]
    public async Task<IActionResult> Index()
    {
        var services = await _db.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View("~/Views/Admin/Services/Index.cshtml", services);
    }

    // GET: /Admin/Services/Create
    [HttpGet("/Admin/Services/Create")]
    public IActionResult Create()
        => View("~/Views/Admin/Services/Create.cshtml", new Service());

    // POST: /Admin/Services/Create
    [HttpPost("/Admin/Services/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Service model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Admin/Services/Create.cshtml", model);

        _db.Services.Add(model);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Services/Edit/5
    [HttpGet("/Admin/Services/Edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service == null) return NotFound();

        return View("~/Views/Admin/Services/Edit.cshtml", service);
    }

    // POST: /Admin/Services/Edit/5
    [HttpPost("/Admin/Services/Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Admin/Services/Edit.cshtml", model);

        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service == null) return NotFound();

        service.Name = model.Name;
        service.DurationMinutes = model.DurationMinutes;
        service.Price = model.Price;

        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Services/Delete/5
    [HttpGet("/Admin/Services/Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service == null) return NotFound();

        return View("~/Views/Admin/Services/Delete.cshtml", service);
    }

    // POST: /Admin/Services/Delete/5
    [HttpPost("/Admin/Services/Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service == null) return NotFound();

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
