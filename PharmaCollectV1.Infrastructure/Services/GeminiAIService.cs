using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PharmaCollectV1.Core.Interfaces.Services;
using System.Text;
using Newtonsoft.Json;

namespace PharmaCollectV1.Infrastructure.Services
{
    public class GeminiAIService : IGeminiAIService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<GeminiAIService> _logger;
        private readonly string _apiKey;
        private readonly string _baseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-pro:generateContent";

        public GeminiAIService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiAIService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiKey = configuration["GeminiAI:ApiKey"] ?? throw new ArgumentNullException("GeminiAI:ApiKey configuration is required");
        }

        public async Task<string> RotayiOptimizeEtAsync(string prompt)
        {
            try
            {
                var sistematikPrompt = $@"
                Sen bir uzmanlık seviyesinde lojistik rota optimizasyon uzmanısın. 
                Sana verilen bilgileri analiz ederek en verimli teslimat rotasını oluştur.
                
                Kullanıcı İsteği:
                {prompt}
                
                Lütfen şu formatta yanıtla:
                1. Optimum ziyaret sırası
                2. Tahmini süre ve mesafe
                3. Yakıt tasarrufu önerileri
                4. Trafik durumunu dikkate alan öneriler
                5. Genel optimizasyon açıklaması
                
                Yanıtını Türkçe ver ve pratik öneriler sun.
                ";

                return await CallGeminiAPIAsync(sistematikPrompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini AI rota optimizasyonu hatası");
                return "Rota optimizasyonu sırasında bir hata oluştu. Lütfen daha sonra tekrar deneyin.";
            }
        }

        public async Task<string> TrafikDurumuAnalizeEtAsync(string prompt)
        {
            try
            {
                var sistematikPrompt = $@"
                Sen trafik analizi uzmanısın. Verilen bölge ve zaman bilgilerine göre trafik durumunu analiz et.
                
                Kullanıcı İsteği:
                {prompt}
                
                Lütfen şu bilgileri ver:
                1. Mevcut trafik durumu (Düşük/Normal/Yoğun/Çok Yoğun)
                2. En uygun çıkış zamanı önerileri
                3. Alternatif rota önerileri
                4. Kaçınılması gereken saatler
                
                Yanıtını Türkçe ver.
                ";

                return await CallGeminiAPIAsync(sistematikPrompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini AI trafik analizi hatası");
                return "Trafik analizi sırasında bir hata oluştu. Varsayılan olarak normal trafik kabul edilebilir.";
            }
        }

        public async Task<string> DoğalDilAciklamasiUretAsync(string prompt)
        {
            try
            {
                var sistematikPrompt = $@"
                Sen PharmaCollect platformunun kullanıcı dostu açıklama uzmanısın.
                Teknik bilgileri sade Türkçe ile açıkla.
                
                Açıklanacak İçerik:
                {prompt}
                
                Lütfen:
                - Anlaşılır dil kullan
                - Özet ve detay ver
                - Kullanıcı için faydalı ipuçları ekle
                - Türkçe yanıtla
                ";

                return await CallGeminiAPIAsync(sistematikPrompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini AI açıklama üretimi hatası");
                return "Açıklama üretilirken bir hata oluştu.";
            }
        }

        public async Task<string> AkilliSiralamaOnerAsync(string prompt)
        {
            try
            {
                var sistematikPrompt = $@"
                Sen akıllı sıralama algoritması uzmanısın. Eczane konumlarını ve önceliklerini analiz ederek
                en verimli ziyaret sırasını belirle.
                
                Veri:
                {prompt}
                
                Dikkate alınacak faktörler:
                1. Coğrafi yakınlık
                2. Trafik durumu
                3. Eczane çalışma saatleri
                4. Öncelik durumu
                5. Yakıt ekonomisi
                
                Sonucu şu formatta ver:
                - Sıralı eczane listesi
                - Her adım için tahmini süre
                - Optimizasyon gerekçeleri
                
                Türkçe yanıtla.
                ";

                return await CallGeminiAPIAsync(sistematikPrompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini AI sıralama önerisi hatası");
                return "Akıllı sıralama önerisi oluşturulamadı. Varsayılan sıralama kullanılabilir.";
            }
        }

        private async Task<string> CallGeminiAPIAsync(string prompt)
        {
            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}?key={_apiKey}", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var geminiResponse = JsonConvert.DeserializeObject<GeminiResponse>(responseBody);
                    
                    return geminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text 
                           ?? "Gemini AI'dan yanıt alınamadı.";
                }
                else
                {
                    _logger.LogWarning("Gemini API hatası: {StatusCode}", response.StatusCode);
                    return "Gemini AI servisi şu anda kullanılamıyor.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini API çağrısı hatası");
                return "AI servisi ile iletişim kurulamadı.";
            }
        }
    }

    // Gemini API Response DTOs
    public class GeminiResponse
    {
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    public class GeminiCandidate
    {
        public GeminiContent? Content { get; set; }
    }

    public class GeminiContent
    {
        public List<GeminiPart>? Parts { get; set; }
    }

    public class GeminiPart
    {
        public string? Text { get; set; }
    }
} 