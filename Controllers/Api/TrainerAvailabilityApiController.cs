using System;
using System.Linq;
using System.Threading.Tasks;
using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Controllers.Api
{
    [ApiController]
    [AllowAnonymous]            // ✅ Bu controller'daki her endpoint auth'suz olur
    [Route("api")]
    public class TrainerAvailabilityApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TrainerAvailabilityApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /api/trainers/{trainerId}/availability
        [HttpGet("trainers/{trainerId}/availability")]
        public async Task<IActionResult> GetByTrainer(string trainerId)
        {
            var list = await _db.TrainerAvailabilities
                .Where(x => x.TrainerId == trainerId)
                .OrderBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .Select(x => new TrainerAvailabilityDto
                {
                    Id = x.Id,
                    TrainerId = x.TrainerId,
                    DayOfWeek = (int)x.DayOfWeek,
                    DayName = TurkishDay(x.DayOfWeek),
                    StartTime = x.StartTime.ToString(@"hh\:mm"),
                    EndTime = x.EndTime.ToString(@"hh\:mm"),
                    Note = x.Note
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: /api/availability?trainerId=...&dayOfWeek=1
        [HttpGet("availability")]
        public async Task<IActionResult> GetAll([FromQuery] string? trainerId, [FromQuery] int? dayOfWeek)
        {
            var q = _db.TrainerAvailabilities.AsQueryable();

            if (!string.IsNullOrWhiteSpace(trainerId))
                q = q.Where(x => x.TrainerId == trainerId);

            if (dayOfWeek.HasValue)
                q = q.Where(x => (int)x.DayOfWeek == dayOfWeek.Value);

            var list = await q
                .OrderBy(x => x.TrainerId)
                .ThenBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .Select(x => new TrainerAvailabilityDto
                {
                    Id = x.Id,
                    TrainerId = x.TrainerId,
                    DayOfWeek = (int)x.DayOfWeek,
                    DayName = TurkishDay(x.DayOfWeek),
                    StartTime = x.StartTime.ToString(@"hh\:mm"),
                    EndTime = x.EndTime.ToString(@"hh\:mm"),
                    Note = x.Note
                })
                .ToListAsync();

            return Ok(list);
        }

        private static string TurkishDay(DayOfWeek d) => d switch
        {
            DayOfWeek.Monday => "Pazartesi",
            DayOfWeek.Tuesday => "Salı",
            DayOfWeek.Wednesday => "Çarşamba",
            DayOfWeek.Thursday => "Perşembe",
            DayOfWeek.Friday => "Cuma",
            DayOfWeek.Saturday => "Cumartesi",
            DayOfWeek.Sunday => "Pazar",
            _ => d.ToString()
        };
    }
}
