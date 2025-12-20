using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(5, 600)]
        public int DurationMinutes { get; set; }

        [Range(0, 1_000_000)]
        public decimal Price { get; set; }
    }
}
