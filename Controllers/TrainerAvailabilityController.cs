using System.Linq;
using System.Threading.Tasks;
using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerAvailabilityController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _users;

        public TrainerAvailabilityController(ApplicationDbContext db, UserManager<ApplicationUser> users)
        {
            _db = db;
            _users = users;
        }

        // GET: /Trainer/Availability
        [HttpGet("/Trainer/Availability")]
        public async Task<IActionResult> Index()
        {
            var trainerId = _users.GetUserId(User)!;

            var items = await _db.TrainerAvailabilities
                .Where(x => x.TrainerId == trainerId)
                .OrderBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .ToListAsync();

            var vm = new TrainerAvailabilityIndexViewModel
            {
                Items = items
            };

            return View("~/Views/Trainer/Availability/Index.cshtml", vm);
        }

        // POST: /Trainer/Availability/Create
        [HttpPost("/Trainer/Availability/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainerAvailabilityIndexViewModel vm)
        {
            var trainerId = _users.GetUserId(User)!;

            if (!ModelState.IsValid)
                return await ReloadIndexWithItems(vm, trainerId);

            if (vm.Create.EndTime <= vm.Create.StartTime)
            {
                ModelState.AddModelError("", "Bitiþ saati baþlangýç saatinden sonra olmalý.");
                return await ReloadIndexWithItems(vm, trainerId);
            }

            // ? Çakýþma kontrolü (ayný gün + zaman aralýðý kesiþiyor mu?)
            var overlaps = await _db.TrainerAvailabilities.AnyAsync(x =>
                x.TrainerId == trainerId &&
                x.DayOfWeek == vm.Create.DayOfWeek &&
                vm.Create.StartTime < x.EndTime &&
                vm.Create.EndTime > x.StartTime);

            if (overlaps)
            {
                ModelState.AddModelError("", "Bu saat aralýðý baþka bir müsaitlikle çakýþýyor.");
                return await ReloadIndexWithItems(vm, trainerId);
            }

            var entity = new TrainerAvailability
            {
                TrainerId = trainerId,
                DayOfWeek = vm.Create.DayOfWeek,
                StartTime = vm.Create.StartTime,
                EndTime = vm.Create.EndTime,
                Note = string.IsNullOrWhiteSpace(vm.Create.Note) ? null : vm.Create.Note.Trim()
            };

            _db.TrainerAvailabilities.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: /Trainer/Availability/Delete/5
        [HttpPost("/Trainer/Availability/Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trainerId = _users.GetUserId(User)!;

            var entity = await _db.TrainerAvailabilities
                .FirstOrDefaultAsync(x => x.Id == id && x.TrainerId == trainerId);

            if (entity == null)
                return NotFound();

            _db.TrainerAvailabilities.Remove(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> ReloadIndexWithItems(TrainerAvailabilityIndexViewModel vm, string trainerId)
        {
            vm.Items = await _db.TrainerAvailabilities
                .Where(x => x.TrainerId == trainerId)
                .OrderBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .ToListAsync();

            return View("~/Views/Trainer/Availability/Index.cshtml", vm);
        }
    }
}
