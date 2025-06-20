using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace PharmaCollectV1.Infrastructure.Services
{
    public interface ITrafficService
    {
        Task<string> GetCurrentTrafficConditionAsync(double lat, double lng);
        Task<TrafficInfo> GetDetailedTrafficAsync(double originLat, double originLng, double destLat, double destLng);
        Task<List<TrafficInfo>> GetMultiPointTrafficAsync(List<(double lat, double lng)> points);
    }

    public class TrafficInfo
    {
        public string Condition { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string DurationInTraffic { get; set; } = string.Empty;
        public string Distance { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public int DelayMinutes { get; set; }
    }

    public class TrafficService : ITrafficService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public TrafficService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = _configuration["GoogleMaps:ApiKey"];
        }

        public async Task<string> GetCurrentTrafficConditionAsync(double lat, double lng)
        {
            try
            {
                // İstanbul merkezi ile karşılaştırma yaparak trafik durumu tahmini
                var trafficInfo = await GetDetailedTrafficAsync(41.0082, 28.9784, lat, lng);
                return trafficInfo?.Recommendation ?? GetFallbackTrafficCondition();
            }
            catch
            {
                return GetFallbackTrafficCondition();
            }
        }

        public async Task<TrafficInfo> GetDetailedTrafficAsync(double originLat, double originLng, double destLat, double destLng)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                    return GetFallbackTrafficInfo();

                var origin = $"{originLat},{originLng}";
                var destination = $"{destLat},{destLng}";
                var url = $"https://maps.googleapis.com/maps/api/directions/json?" +
                         $"origin={origin}&destination={destination}&" +
                         $"departure_time=now&traffic_model=best_guess&" +
                         $"key={_apiKey}&region=tr&language=tr";

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonDoc = JsonDocument.Parse(content);
                    var routes = jsonDoc.RootElement.GetProperty("routes");
                    
                    if (routes.GetArrayLength() > 0)
                    {
                        var route = routes[0];
                        var legs = route.GetProperty("legs")[0];
                        
                        var duration = legs.GetProperty("duration");
                        var durationInTraffic = legs.TryGetProperty("duration_in_traffic", out var trafficElement) ? 
                            trafficElement : duration;
                        var distance = legs.GetProperty("distance");

                        var normalDuration = duration.GetProperty("value").GetInt32();
                        var trafficDuration = durationInTraffic.GetProperty("value").GetInt32();
                        var delaySeconds = trafficDuration - normalDuration;
                        var delayMinutes = delaySeconds / 60;

                        return new TrafficInfo
                        {
                            Duration = duration.GetProperty("text").GetString() ?? "",
                            DurationInTraffic = durationInTraffic.GetProperty("text").GetString() ?? "",
                            Distance = distance.GetProperty("text").GetString() ?? "",
                            DelayMinutes = delayMinutes,
                            Condition = GenerateTrafficCondition(delayMinutes),
                            Recommendation = GenerateTrafficRecommendation(delayMinutes, DateTime.Now)
                        };
                    }
                }

                return GetFallbackTrafficInfo();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Traffic API error: {ex.Message}");
                return GetFallbackTrafficInfo();
            }
        }

        public async Task<List<TrafficInfo>> GetMultiPointTrafficAsync(List<(double lat, double lng)> points)
        {
            var trafficInfos = new List<TrafficInfo>();
            
            for (int i = 0; i < points.Count - 1; i++)
            {
                var current = points[i];
                var next = points[i + 1];
                var trafficInfo = await GetDetailedTrafficAsync(current.lat, current.lng, next.lat, next.lng);
                trafficInfos.Add(trafficInfo);
            }

            return trafficInfos;
        }

        private string GenerateTrafficCondition(int delayMinutes)
        {
            return delayMinutes switch
            {
                <= 2 => "Akıcı trafik",
                <= 10 => "Hafif yoğunluk",
                <= 20 => "Orta yoğunluk",
                <= 40 => "Yoğun trafik",
                _ => "Çok yoğun trafik"
            };
        }

        private string GenerateTrafficRecommendation(int delayMinutes, DateTime currentTime)
        {
            var recommendations = new List<string>();
            var hour = currentTime.Hour;
            var dayOfWeek = currentTime.DayOfWeek;

            // Gecikme bazlı öneriler
            if (delayMinutes > 30)
                recommendations.Add("Çok yoğun trafik - Alternatif rotalar kullanın");
            else if (delayMinutes > 15)
                recommendations.Add("Yoğun trafik - Ekstra süre ayırın");
            else if (delayMinutes > 5)
                recommendations.Add("Orta trafik - Normal sürede varış");
            else
                recommendations.Add("Akıcı trafik - Hızlı teslimat imkanı");

            // Zaman bazlı öneriler
            if (hour >= 7 && hour <= 9)
                recommendations.Add("Sabah trafiği - Ana yolları tercih etmeyin");
            else if (hour >= 17 && hour <= 19)
                recommendations.Add("Akşam trafiği - Toplu taşıma saatlerini dikkate alın");
            else if (hour >= 12 && hour <= 14)
                recommendations.Add("Öğle saatleri - Restoran bölgelerinde yavaşlama olabilir");

            // Hafta sonu kontrolü
            if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
            {
                if (hour >= 10 && hour <= 16)
                    recommendations.Add("Hafta sonu - AVM ve rekreasyon alanları çevresinde yoğunluk");
            }

            // İstanbul özel önerileri
            if (hour >= 8 && hour <= 10)
                recommendations.Add("Köprü geçişlerinde gecikme olabilir");
            else if (hour >= 18 && hour <= 20)
                recommendations.Add("Boğaz köprüleri ve ana arterlerde yoğunluk");

            return recommendations.Any() ? string.Join(", ", recommendations) : "Normal trafik akışı";
        }

        private string GetFallbackTrafficCondition()
        {
            var currentTime = DateTime.Now;
            var hour = currentTime.Hour;
            var dayOfWeek = currentTime.DayOfWeek;
            
            // Hafta sonu kontrolü
            if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
            {
                if (hour >= 10 && hour <= 16) return "Orta yoğunluk - AVM ve sosyal alan trafiği";
                return "Düşük trafik - İdeal teslimat zamanı";
            }
            
            // Hafta içi trafik analizi
            if (hour >= 7 && hour <= 9) return "Yoğun sabah trafiği - Ekstra süre ayırın";
            if (hour >= 17 && hour <= 19) return "Yoğun akşam trafiği - Alternatif rotalar kullanın";
            if (hour >= 12 && hour <= 14) return "Öğle trafiği - Orta yoğunluk";
            if (hour >= 21 || hour <= 6) return "Düşük trafik - Hızlı teslimat imkanı";
            
            return "Normal trafik akışı";
        }

        private TrafficInfo GetFallbackTrafficInfo()
        {
            return new TrafficInfo
            {
                Condition = "Trafik bilgisi alınamadı",
                Duration = "Hesaplanıyor",
                DurationInTraffic = "Hesaplanıyor",
                Distance = "Hesaplanıyor",
                DelayMinutes = 0,
                Recommendation = GetFallbackTrafficCondition()
            };
        }
    }
} 