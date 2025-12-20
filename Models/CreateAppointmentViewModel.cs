using System;
using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class CreateAppointmentViewModel
    {
        [Required]
        public string TrainerId { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartAt { get; set; }

        [Range(15, 240)]
        public int DurationMinutes { get; set; } = 60;

        [Required]
        public string ServiceName { get; set; } = "Fitness";
    }
}
