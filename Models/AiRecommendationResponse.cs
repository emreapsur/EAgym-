using System.Collections.Generic;

namespace EAGymMvcFrontend.Models
{
    public class AiRecommendationResponse
    {
        public string Summary { get; set; } = "";
        public string BmiText { get; set; } = "";

        public List<AiWorkoutDay> WorkoutDays { get; set; } = new();
        public List<string> NutritionTips { get; set; } = new();

        public string Disclaimer { get; set; } = "";
    }

    public class AiWorkoutDay
    {
        public string Title { get; set; } = "";
        public List<string> Items { get; set; } = new();
    }
}
