using System;
using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class TrainerAvailability
    {
        public int Id { get; set; }

        [Required]
        public string TrainerId { get; set; } = default!;

        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
