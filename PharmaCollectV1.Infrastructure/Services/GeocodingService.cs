using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace PharmaCollectV1.Infrastructure.Services
{
    public interface IGeocodingService
    {
        Task<(double? lat, double? lng)> GetCoordinatesFromAddressAsync(string address);
        Task<string> GetAddressFromCoordinatesAsync(double lat, double lng);
    }

    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public GeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = _configuration["GoogleMaps:ApiKey"];
        }

        public async Task<(double? lat, double? lng)> GetCoordinatesFromAddressAsync(string address)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(address))
                    return (null, null);

                var encodedAddress = Uri.EscapeDataString(address);
                var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={_apiKey}&region=tr&language=tr";

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonDoc = JsonDocument.Parse(content);
                    var results = jsonDoc.RootElement.GetProperty("results");
                    
                    if (results.GetArrayLength() > 0)
                    {
                        var location = results[0].GetProperty("geometry").GetProperty("location");
                        var lat = location.GetProperty("lat").GetDouble();
                        var lng = location.GetProperty("lng").GetDouble();
                        
                        return (lat, lng);
                    }
                }

                return (null, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Geocoding error: {ex.Message}");
                return (null, null);
            }
        }

        public async Task<string> GetAddressFromCoordinatesAsync(double lat, double lng)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                    return "Adres bulunamadı";

                var url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={lat},{lng}&key={_apiKey}&region=tr&language=tr";

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonDoc = JsonDocument.Parse(content);
                    var results = jsonDoc.RootElement.GetProperty("results");
                    
                    if (results.GetArrayLength() > 0)
                    {
                        return results[0].GetProperty("formatted_address").GetString() ?? "Adres bulunamadı";
                    }
                }

                return "Adres bulunamadı";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Reverse geocoding error: {ex.Message}");
                return "Adres bulunamadı";
            }
        }
    }
} 