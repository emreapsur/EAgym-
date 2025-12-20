using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class AiRecommendationRequest
    {
        [Range(120, 230)]
        public int HeightCm { get; set; }

        [Range(35, 250)]
        public int WeightKg { get; set; }

        [Required, StringLength(50)]
        public string Goal { get; set; } = "Fit görünüm / form koruma";

        [Required, StringLength(20)]
        public string Level { get; set; } = "Başlangıç";

        [Range(2, 6)]
        public int DaysPerWeek { get; set; } = 3;

        public List<string> Equipment { get; set; } = new();

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
