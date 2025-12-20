using System.Collections.Generic;
using EAGymMvcFrontend.Models;

namespace EAGymMvcFrontend.Models
{
    public class TrainerAvailabilityIndexViewModel
    {
        public CreateTrainerAvailabilityViewModel Create { get; set; } = new();
        public List<TrainerAvailability> Items { get; set; } = new();
    }
}
