using EAGymMvcFrontend.Models;

namespace EAGymMvcFrontend.Services
{
    public interface IAiRecommendationService
    {
        AiRecommendationResponse Generate(AiRecommendationRequest req);
    }
}
