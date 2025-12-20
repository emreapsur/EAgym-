using System;
using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        // Identity User Id (string)
        [Required]
        public string MemberId { get; set; } = string.Empty;

        // Identity User Id (string)
        [Required]
        public string TrainerId { get; set; } = string.Empty;

        [Required]
        public DateTime StartAt { get; set; }

        [Range(15, 240)]
        public int DurationMinutes { get; set; } = 60;

        [Required, StringLength(100)]
        public string ServiceName { get; set; } = "Fitness";

        [Range(0, 999999)]
        public decimal Price { get; set; } = 0;

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public string? RejectionReason { get; set; }
        public string? RejectionNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
