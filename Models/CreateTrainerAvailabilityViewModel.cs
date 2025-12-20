using System;
using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class CreateTrainerAvailabilityViewModel
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public string? Note { get; set; }
    }
}
