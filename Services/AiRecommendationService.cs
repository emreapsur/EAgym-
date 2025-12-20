using System;
using System.Collections.Generic;
using System.Linq;
using EAGymMvcFrontend.Models;

namespace EAGymMvcFrontend.Services
{
    public class AiRecommendationService : IAiRecommendationService
    {
        public AiRecommendationResponse Generate(AiRecommendationRequest req)
        {
            // BMI
            var h = req.HeightCm / 100.0;
            var bmi = req.WeightKg / (h * h);
            var bmiText = $"BMI: {bmi:0.0} • " + (bmi switch
            {
                < 18.5 => "Zayıf",
                < 25.0 => "Normal",
                < 30.0 => "Fazla kilolu",
                _ => "Obezite aralığı"
            });

            // hedefe göre protein
            var proteinPerKg = req.Goal.Contains("Kas", StringComparison.OrdinalIgnoreCase) ? 2.0
                              : req.Goal.Contains("Kilo", StringComparison.OrdinalIgnoreCase) ? 1.8
                              : 1.6;

            var protein = (int)Math.Round(req.WeightKg * proteinPerKg);

            // ekipman quick flags
            var eq = (req.Equipment ?? new List<string>()).Select(x => x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
            bool hasDb = eq.Contains("Dambıl");
            bool hasBar = eq.Contains("Barbell");
            bool hasCable = eq.Contains("Kablo makinesi");
            bool hasBand = eq.Contains("Elastik bant");
            bool hasTread = eq.Contains("Koşu bandı");

            // hareket varyasyon seçiciler
            string Squat() =>
                hasBar ? "Barbell Back Squat: 4x6-8"
              : hasDb ? "Goblet Squat (Dambıl): 3x10"
              : "Bodyweight Squat: 3x12";

            string Hinge() =>
                hasBar ? "Romanian Deadlift (Barbell): 3x8"
              : hasDb ? "Romanian Deadlift (Dambıl): 3x10"
              : "Hip Hinge (Good morning / band): 3x12";

            string Push() =>
                hasBar ? "Bench Press (Barbell): 3x6-8"
              : hasDb ? "Dumbbell Press: 3x8-10"
              : "Şınav (Push-up): 3xAMRAP";

            string Pull() =>
                hasCable ? "Lat Pulldown (Kablo): 3x10"
              : hasDb ? "One-Arm Dumbbell Row: 3x10"
              : hasBand ? "Band Row: 3x12"
              : "Inverted Row / Doorway Row: 3x10";

            string Cardio() =>
                hasTread ? "Kardiyo: Koşu bandı 15–20 dk (Zone-2)"
              : "Kardiyo: 15–20 dk tempolu yürüyüş";

            string Core1() => "Plank: 3x30–45 sn";
            string Core2() => "Dead Bug: 3x10/10";
            string Mobility() => "Mobilite: 6–8 dk (kalça + omuz)";

            // gün planı
            var days = new List<AiWorkoutDay>();
            int d = Math.Clamp(req.DaysPerWeek, 2, 6);

            if (d == 2)
            {
                days.Add(Day("1. Gün (Full Body A)", new[] { "Isınma: 8 dk", Squat(), Push(), Pull(), Core1(), Mobility() }));
                days.Add(Day("2. Gün (Full Body B)", new[] { "Isınma: 8 dk", Hinge(), "Lunge / Split Squat: 3x10", "Overhead Press: 3x8-10", Pull(), Core2(), Cardio() }));
            }
            else if (d == 3)
            {
                days.Add(Day("1. Gün (Full Body)", new[] { "Isınma: 8 dk", Squat(), Push(), Pull(), Core1(), Mobility() }));
                days.Add(Day("2. Gün (Üst Vücut)", new[] { "Isınma: 6 dk", "Overhead Press: 3x8", Pull(), "Incline Press: 3x10", "Biceps Curl: 3x12", "Triceps: 3x12", Core2() }));
                days.Add(Day("3. Gün (Alt + Core)", new[] { "Isınma: 8 dk", Hinge(), "Leg Press / Step-up: 3x10", "Walking Lunge: 2x12", Core1(), Cardio() }));
            }
            else if (d == 4)
            {
                days.Add(Day("1. Gün (Upper A)", new[] { "Isınma: 6 dk", Push(), Pull(), "Incline Press: 3x10", "Face Pull / Rear Delt: 3x12", Core2() }));
                days.Add(Day("2. Gün (Lower A)", new[] { "Isınma: 8 dk", Squat(), Hinge(), "Calf Raise: 3x12", Core1(), Mobility() }));
                days.Add(Day("3. Gün (Upper B)", new[] { "Isınma: 6 dk", "Overhead Press: 3x8", Pull(), "Chest Fly / Push-up: 3x12", "Arms superset: 2 tur", Core2() }));
                days.Add(Day("4. Gün (Lower B + Cardio)", new[] { "Isınma: 8 dk", "Lunge / Split Squat: 3x10", Hinge(), Core1(), Cardio() }));
            }
            else
            {
                // 5-6 gün: PPL + 1-2 aksesuar
                days.Add(Day("1. Gün (Push)", new[] { "Isınma: 6 dk", Push(), "Overhead Press: 3x8", "Incline Press: 3x10", "Lateral Raise: 3x12", "Triceps: 3x12" }));
                days.Add(Day("2. Gün (Pull)", new[] { "Isınma: 6 dk", Pull(), "Row varyasyonu: 3x10", "Rear Delt: 3x12", "Biceps: 3x12", Core2() }));
                days.Add(Day("3. Gün (Legs)", new[] { "Isınma: 8 dk", Squat(), Hinge(), "Leg Curl: 3x12", "Calf Raise: 3x12", Core1() }));
                days.Add(Day("4. Gün (Full Body / Kondisyon)", new[] { "Isınma: 8 dk", "Circuit: 4 tur (Squat/Push/Pull)", Core2(), Cardio() }));
                if (d >= 5) days.Add(Day("5. Gün (Zayıf Bölge + Mobilite)", new[] { "Seçtiğin zayıf bölgeye 4 hareket", Mobility(), Cardio() }));
                if (d >= 6) days.Add(Day("6. Gün (Aktif Dinlenme)", new[] { "40–60 dk yürüyüş", "Esneme 10 dk" }));
            }

            // beslenme notları (basit, genel)
            var nutrition = new List<string>
            {
                $"Protein hedefi: ~{protein} g/gün (hedefe göre ayarlı).",
                "Sebze + lif: her öğünde 1 porsiyon ekle.",
                "Su: günde 2–2.5L (antrenman günlerinde +0.5L).",
                "Uyku: 7–8 saat → toparlanma ve performans için kritik.",
            };

            if (req.Goal.Contains("Kilo", StringComparison.OrdinalIgnoreCase))
                nutrition.Add("Kilo verme: şekerli içecekleri kes, porsiyonları %10–15 küçült.");
            if (req.Goal.Contains("Kas", StringComparison.OrdinalIgnoreCase))
                nutrition.Add("Kas kazanımı: antrenman sonrası 25–35g protein + karbonhidrat ekle.");

            if (!string.IsNullOrWhiteSpace(req.Notes))
                nutrition.Add("Notlar dikkate alındı: ağrı/limit varsa hareketleri daha hafif varyasyonla uygula.");

            return new AiRecommendationResponse
            {
                Summary = $"Hedef: {req.Goal} • Seviye: {req.Level} • Haftada {d} gün • 45–60 dk",
                BmiText = bmiText,
                WorkoutDays = days,
                NutritionTips = nutrition,
                Disclaimer = "Uyarı: Bu öneriler genel bilgilendirme amaçlıdır. Ağrı/rahatsızlık varsa profesyonele danış."
            };
        }

        private static AiWorkoutDay Day(string title, IEnumerable<string> items)
        {
            return new AiWorkoutDay
            {
                Title = title,
                Items = items.ToList()
            };
        }
    }
}
