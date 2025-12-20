using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using EAGymMvcFrontend.Models;

namespace EAGymMvcFrontend.Services
{
    public class OpenAiRecommendationService : IAiRecommendationService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public OpenAiRecommendationService(IConfiguration config)
        {
            _config = config;

            var apiKey = _config["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("OpenAI ApiKey appsettings.json içinde bulunamadı.");

            _http = new HttpClient
            {
                BaseAddress = new Uri("https://api.openai.com/")
            };

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);
        }

        public AiRecommendationResponse Generate(AiRecommendationRequest req)
        {
            return GenerateAsync(req).GetAwaiter().GetResult();
        }

        private async Task<AiRecommendationResponse> GenerateAsync(AiRecommendationRequest req)
        {
            // ✅ Prompt (fitness koçu gibi cevap)
            var prompt = $@"
Sen profesyonel bir fitness antrenörüsün.
Kişiye özel program önerisi ver.

Boy: {req.HeightCm} cm
Kilo: {req.WeightKg} kg
Hedef: {req.Goal}
Seviye: {req.Level}
Haftada gün: {req.DaysPerWeek}
Ekipman: {string.Join(", ", req.Equipment)}
Ek not: {req.Notes}

Yanıt formatı:
1) Kısa Özet (1 paragraf)
2) Haftalık Antrenman Planı (Gün 1..Gün N)
3) Beslenme Önerileri (madde madde)
4) Uyarı (kısa)
";

            // ✅ OpenAI Chat Completions isteği (Model = gpt-4o)
            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "system", content = "Sen deneyimli bir fitness koçusun. Kısa, net ve uygulanabilir yaz." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.7
            };

            var json = JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _http.PostAsync("v1/chat/completions", httpContent);

            // Hata varsa body ile birlikte yakalayalım
            var responseJson = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"OpenAI API Hatası ({(int)response.StatusCode}): {responseJson}");

            using var doc = JsonDocument.Parse(responseJson);

            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            return new AiRecommendationResponse
            {
                Summary = "ChatGPT (gpt-4o) tarafından oluşturulan kişisel öneri",
                NutritionTips = new List<string> { text },
                Disclaimer = "Bu içerik yapay zekâ tarafından üretilmiştir. Sağlık/rahatsızlık durumlarında uzmana danış."
            };
        }
    }
}
