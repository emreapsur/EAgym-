namespace EAGymMvcFrontend.Models.Dtos
{
    public class TrainerAvailabilityDto
    {
        public int Id { get; set; }
        public string TrainerId { get; set; } = default!;
        public int DayOfWeek { get; set; }          // 0..6
        public string DayName { get; set; } = "";   // Pazartesi...
        public string StartTime { get; set; } = ""; // "18:00"
        public string EndTime { get; set; } = "";   // "22:00"
        public string? Note { get; set; }
    }
}
