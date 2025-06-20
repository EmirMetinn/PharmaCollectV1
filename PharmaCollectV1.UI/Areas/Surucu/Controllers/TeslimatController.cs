using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Infrastructure.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using PharmaCollectV1.UI.Areas.Surucu.Views.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace PharmaCollectV1.UI.Areas.Surucu.Controllers
{
    [Area("Surucu")]
    public class TeslimatController : Controller
    {
        private readonly ITeslimatService _teslimatService;
        private readonly IIhaleService _ihaleService;
        private readonly RotaOptimizasyonService _rotaOptimizasyonService;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ITrafficService _trafficService;

        public TeslimatController(
            ITeslimatService teslimatService,
            IIhaleService ihaleService,
            RotaOptimizasyonService rotaOptimizasyonService,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            ITrafficService trafficService)
        {
            _teslimatService = teslimatService;
            _ihaleService = ihaleService;
            _rotaOptimizasyonService = rotaOptimizasyonService;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
            _trafficService = trafficService;
        }

        public async Task<IActionResult> Detaylar(int ihaleId)
        {
            try
            {
                var surucuId = 1; // Geçici olarak ID=1
                var dtoList = await _teslimatService.GetIhaleTeslimatlarAsync(ihaleId, surucuId);
                var viewModelList = dtoList.Select(dto => new TeslimatViewModel
                {
                    Id = dto.Id,
                    EczaneAdi = dto.Eczane?.EczaneAdi ?? "Bilinmeyen Eczane",
                    Adres = dto.Eczane?.Adres ?? "Adres bilgisi yok",
                    Telefon = dto.Eczane?.Telefon ?? "Telefon bilgisi yok",
                    TeslimatTarihi = dto.TeslimatTarihi,
                    Durum = dto.Durum.ToString()
                }).ToList();
                ViewBag.Ihale = await _ihaleService.GetByIdAsync(ihaleId);
                return View(viewModelList);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Teslimat detayları yüklenirken bir hata oluştu.";
                return View(new List<TeslimatViewModel>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> DurumGuncelle(int teslimatId, string yeniDurum)
        {
            try
            {
                await _teslimatService.TeslimatDurumunuGuncelle(teslimatId, yeniDurum);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Durum güncellenirken bir hata oluştu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> TopluDurumGuncelle(int ihaleId, string yeniDurum)
        {
            try
            {
                var surucuId = 1; // Geçici olarak ID=1
                await _teslimatService.TopluTeslimatDurumunuGuncelle(ihaleId, surucuId, yeniDurum);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Durumlar güncellenirken bir hata oluştu." });
            }
        }

        public async Task<IActionResult> Rota(int ihaleId)
        {
            try
            {
                // Gerçek verileri al
                var surucuId = 1; // Geçici olarak ID=1
                var dtoList = await _teslimatService.GetIhaleTeslimatlarAsync(ihaleId, surucuId);
                
                if (dtoList == null || !dtoList.Any())
                {
                    ViewBag.HataMesaji = "Bu ihale için teslimat kaydı bulunamadı.";
                    return View(new List<TeslimatViewModel>());
                }
                
                // Tüm teslimatları göster (gruplama yapma)
                var eczaneGruplari = dtoList;
                
                var viewModelList = eczaneGruplari.Select(dto => new TeslimatViewModel
                {
                    Id = dto.Id,
                    EczaneAdi = dto.Eczane?.EczaneAdi ?? "Bilinmeyen Eczane",
                    Adres = dto.Eczane?.Adres ?? "Adres bilgisi yok",
                    Telefon = dto.Eczane?.Telefon ?? "Telefon bilgisi yok",
                    TeslimatTarihi = dto.TeslimatTarihi,
                    Durum = dto.Durum.ToString(),
                    Eczane = dto.Eczane // Koordinat bilgileri için Eczane DTO'sunu dahil et
                }).ToList();
                
                // AI ile rota optimizasyonu yap
                viewModelList = await OptimizeRouteWithAI(viewModelList);
                
                // API anahtarlarını ViewBag'e ekle
                ViewBag.GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"];
                ViewBag.GeminiApiKey = _configuration["GeminiAI:ApiKey"];
                ViewBag.IhaleId = ihaleId; // İhale ID'sini JavaScript için ViewBag'e ekle
                
                // Rota analizi verileri (AI'dan gelmezse varsayılan değerler)
                ViewBag.EstimatedDistance = ViewBag.EstimatedDistance ?? "Hesaplanıyor...";
                ViewBag.EstimatedTime = ViewBag.EstimatedTime ?? "Hesaplanıyor...";
                ViewBag.FuelCost = ViewBag.FuelCost ?? "Hesaplanıyor...";
                
                return View(viewModelList);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = $"Rota oluşturulurken bir hata oluştu: {ex.Message}";
                return View(new List<TeslimatViewModel>());
            }
        }

        // Gemini AI ile akıllı rota optimizasyonu (evrensel - her şehir için)
        private async Task<List<TeslimatViewModel>> OptimizeRouteWithAI(List<TeslimatViewModel> teslimatlar)
        {
            try
            {
                string apiKey = _configuration["GeminiAI:ApiKey"];
                string baseUrl = _configuration["GeminiAI:BaseUrl"];
                
                if (string.IsNullOrEmpty(apiKey) || teslimatlar.Count <= 1)
                {
                    return teslimatlar;
                }

                // Adres listesini hazırla
                var adresListesi = teslimatlar.Select((t, i) => new
                {
                    Index = i,
                    Name = t.EczaneAdi ?? $"Eczane {i + 1}",
                    Address = t.Adres ?? "Adres bilgisi yok"
                }).ToList();

                var promptText = $@"
SEN BİR PROFESYONEL ROTA OPTİMİZASYON UZMANISSIN. 

ÖNEMLİ: Bu adresler GERÇEK adreslerdir. SAHİP ADRES VEYA KOORDİNAT ÜRETME!

GERÇEK TESLİMAT NOKTALARI:
{string.Join("\n", adresListesi.Select(a => $"📍 {a.Index}. {a.Name}: {a.Address}"))}

ROTA OPTİMİZASYON KURALLARI:
1. Adresleri analiz ederek şehir/bölgeyi tespit et
2. Coğrafi yakınlık ve trafik akışını değerlendir
3. En kısa mesafe + en az zaman = optimal rota
4. Şehir içi trafik, köprü/geçiş noktalarını dikkate al
5. Gerçek Türkiye coğrafyasını kullan

ÖZEL DURUMLAR:
- İstanbul: Anadolu yakası → Avrupa yakası sırası
- Ankara: Merkez ilçeler → dış ilçeler sırası
- İzmir: Konak/Karşıyaka → diğer ilçeler sırası
- Diğer şehirler: Merkez → çevre ilçeler sırası

SADECE JSON ÇIKTI VER:
{{
  ""optimizedOrder"": [0, 2, 1, 3],
  ""estimatedDistance"": ""X-Y km"",
  ""estimatedTime"": ""X-Y dk"",
  ""fuelCost"": ""₺X-Y""
}}

optimizedOrder: Coğrafyaya göre en mantıklı teslimat sırası
estimatedDistance: Şehir trafiği dikkate alınarak gerçekçi mesafe
estimatedTime: Trafik ve coğrafi duruma göre süre
fuelCost: Güncel yakıt fiyatlarına göre maliyet";

                var request = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = promptText } } }
                    },
                    generationConfig = new
                    {
                        temperature = 0.3,
                        maxOutputTokens = 200
                    }
                };

                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

                // Debug için request logla
                System.Diagnostics.Debug.WriteLine($"=== ROTA OPTIMIZATION REQUEST ===");
                System.Diagnostics.Debug.WriteLine($"API URL: {baseUrl}");
                System.Diagnostics.Debug.WriteLine($"Teslimat Count: {teslimatlar.Count}");
                System.Diagnostics.Debug.WriteLine($"Request: {JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = true })}");
                
                var response = await _httpClient.PostAsync(baseUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                // Debug için response logla
                System.Diagnostics.Debug.WriteLine($"=== ROTA OPTIMIZATION RESPONSE ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Response: {responseContent}");
                
                if (response.IsSuccessStatusCode)
                {
                    var responseObj = JsonSerializer.Deserialize<JsonElement>(responseContent);
                    
                    string aiResponse = responseObj
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    // JSON parse et
                    var routeData = JsonSerializer.Deserialize<JsonElement>(aiResponse);
                    var optimizedOrder = routeData.GetProperty("optimizedOrder").EnumerateArray()
                        .Select(x => x.GetInt32()).ToList();

                    // Rota analizi verilerini al
                    string estimatedDistance = "Hesaplanıyor...";
                    string estimatedTime = "Hesaplanıyor...";
                    string fuelCost = "Hesaplanıyor...";
                    
                    if (routeData.TryGetProperty("estimatedDistance", out var distanceElement))
                        estimatedDistance = distanceElement.GetString() ?? "Bilinmiyor";
                    if (routeData.TryGetProperty("estimatedTime", out var timeElement))
                        estimatedTime = timeElement.GetString() ?? "Bilinmiyor";
                    if (routeData.TryGetProperty("fuelCost", out var costElement))
                        fuelCost = costElement.GetString() ?? "Bilinmiyor";

                    // ViewBag'e rota analizi verilerini ekle
                    ViewBag.EstimatedDistance = estimatedDistance;
                    ViewBag.EstimatedTime = estimatedTime;
                    ViewBag.FuelCost = fuelCost;
                    System.Diagnostics.Debug.WriteLine($"AI Rota Analizi - Mesafe: {estimatedDistance}, Süre: {estimatedTime}, Maliyet: {fuelCost}");

                    // Optimized sıralamayı uygula
                    var optimizedList = new List<TeslimatViewModel>();
                    foreach (var index in optimizedOrder)
                    {
                        if (index < teslimatlar.Count)
                        {
                            optimizedList.Add(teslimatlar[index]);
                        }
                    }

                    return optimizedList.Any() ? optimizedList : teslimatlar;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AI Route Optimization Error: {ex.Message}");
            }

            // AI çalışmazsa orijinal sıralamayı koru
            return teslimatlar;
        }

        [HttpPost]
        public async Task<IActionResult> GetGeminiAIRecommendations(int ihaleId)
        {
            try
            {
                string apiKey = _configuration["GeminiAI:ApiKey"];
                string baseUrl = _configuration["GeminiAI:BaseUrl"];
                
                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(baseUrl))
                {
                    return Json(new { success = false, message = "API yapılandırması eksik." });
                }

                // Gerçek teslimat verilerini al
                var surucuId = 1;
                var teslimatlar = await _teslimatService.GetIhaleTeslimatlarAsync(ihaleId, surucuId);
                var ihale = await _ihaleService.GetByIdAsync(ihaleId);

                // DEBUG: Teslimat sayısını logla
                System.Diagnostics.Debug.WriteLine($"=== AI RECOMMENDATIONS DEBUG ===");
                System.Diagnostics.Debug.WriteLine($"İhale ID: {ihaleId}, Sürücü ID: {surucuId}");
                System.Diagnostics.Debug.WriteLine($"Teslimat Sayısı: {teslimatlar?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"İhale Adı: {ihale?.UrunAdi ?? "NULL"}");
                
                if (teslimatlar != null && teslimatlar.Any())
                {
                    foreach (var t in teslimatlar)
                    {
                        System.Diagnostics.Debug.WriteLine($"- Teslimat ID: {t.Id}, Eczane: {t.Eczane?.EczaneAdi ?? "NULL"}, Adres: {t.Eczane?.Adres ?? "NULL"}");
                    }
                }

                var currentTime = DateTime.Now;
                var timeOfDay = GetTimeOfDayDescription(currentTime);
                var dayOfWeek = GetDayOfWeekInTurkish(currentTime.DayOfWeek);

                // Teslimat sayısı kontrolü
                if (teslimatlar == null || !teslimatlar.Any())
                {
                    return Json(new { 
                        success = false, 
                        message = "Bu ihale için teslimat bulunamadı. Lütfen ana sayfadan aktif ihaleleri kontrol edin.",
                        debugInfo = $"İhale ID: {ihaleId}, Sürücü ID: {surucuId}"
                    });
                }

                // Teslimat bilgilerini hazırla
                var teslimatBilgileri = teslimatlar.Select(t => new
                {
                    EczaneAdi = t.Eczane?.EczaneAdi ?? "Bilinmeyen",
                    Adres = t.Eczane?.Adres ?? "Bilinmeyen adres"
                }).ToList();

                // Dinamik AI prompt - Detaylı analiz
                var promptText = $@"
Sen bir deneyimli teslimat uzmanısın. {ihale?.UrunAdi ?? "İlaç"} teslimatı için DETAYLI ANLIK durum analizi yap.

📦 TESLİMAT BİLGİLERİ:
• Toplam Eczane: {teslimatlar.Count}
• İhale: {ihale?.UrunAdi ?? "Bilinmeyen"}
• Tedarikçi: {ihale?.TedarikciAdi ?? "Bilinmeyen"}

📍 HEDEF LOKASYONLAR:
{string.Join("\n", teslimatBilgileri.Select((t, i) => $"• {i + 1}. {t.EczaneAdi} - {t.Adres}"))}

🕐 ANLIK DURUM ANALİZİ:
• Tarih: {currentTime:dd.MM.yyyy} {dayOfWeek}
• Saat: {currentTime:HH:mm} ({timeOfDay})
• Trafik Yoğunluğu: {await GetTrafficConditionAsync(teslimatlar)}

5 DETAYLI ÖNERİ VER:

1. ⏰ ZAMAN STRATEJİSİ: Bu saatte çıkış optimizasyonu
2. 🚗 TRAFİK & ROTA: Hangi güzergahı seçmeli?
3. ⚠️ RİSK YÖNETİMİ: Dikkat edilecek noktalar
4. 💡 VERİMLİLİK: Zaman ve yakıt tasarrufu ipuçları
5. 📍 LOKASYON TAVSİYELERİ: Adres bazlı özel notlar

Her öneriyi <strong>📌 Başlık</strong> - Detaylı açıklama formatında ver.
Gerçek İstanbul/Türkiye trafiği ve coğrafyasını dikkate al.
Öneriler arasında <br><br> koy.

ÖRNEK:
<strong>⏰ Sabah Trafiği Avantajı</strong> - Bu saatte ana arterler daha az yoğun. Köprü geçişlerini 09:30'dan önce tamamla.<br><br>

Gerçek adresleri analiz et, genel öneriler verme!";

                var request = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = promptText }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.8,
                        maxOutputTokens = 300
                    }
                };
                
                // API isteği gönder
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);
                
                // Debug için request bilgilerini logla
                System.Diagnostics.Debug.WriteLine($"=== GEMINI AI REQUEST ===");
                System.Diagnostics.Debug.WriteLine($"API URL: {baseUrl}");
                System.Diagnostics.Debug.WriteLine($"API Key: {apiKey?.Substring(0, 10)}...");
                System.Diagnostics.Debug.WriteLine($"Request JSON: {JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = true })}");
                
                var response = await _httpClient.PostAsync(baseUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                // Debug için response bilgilerini logla
                System.Diagnostics.Debug.WriteLine($"=== GEMINI AI RESPONSE ===");
                System.Diagnostics.Debug.WriteLine($"Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Response Headers: {string.Join(", ", response.Headers.Select(h => $"{h.Key}: {string.Join(",", h.Value)}"))}");
                System.Diagnostics.Debug.WriteLine($"Response Content: {responseContent}");
                
                if (response.IsSuccessStatusCode)
                {
                    var responseObj = JsonSerializer.Deserialize<JsonElement>(responseContent);
                    
                    // Yanıttan metin içeriğini çıkar
                    string aiResponse = responseObj
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();
                    
                    return Json(new { success = true, recommendations = aiResponse });
                }
                else
                {
                    // Detaylı hata mesajı döndür
                    return Json(new { success = false, message = $"API Hatası [{response.StatusCode}]: {responseContent}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }



        private string GetTimeOfDayDescription(DateTime time)
        {
            var hour = time.Hour;
            if (hour >= 6 && hour < 12) return "sabah";
            if (hour >= 12 && hour < 18) return "öğleden sonra";
            if (hour >= 18 && hour < 22) return "akşam";
            return "gece";
        }

        private string GetDayOfWeekInTurkish(DayOfWeek dayOfWeek)
        {
            return dayOfWeek switch
            {
                DayOfWeek.Monday => "Pazartesi",
                DayOfWeek.Tuesday => "Salı",
                DayOfWeek.Wednesday => "Çarşamba",
                DayOfWeek.Thursday => "Perşembe",
                DayOfWeek.Friday => "Cuma",
                DayOfWeek.Saturday => "Cumartesi",
                DayOfWeek.Sunday => "Pazar",
                _ => "Bilinmeyen"
            };
        }



        private async Task<string> GetTrafficConditionAsync(List<TeslimatDTO> teslimatlar)
        {
            try
            {
                // İlk teslimatın koordinatlarını kullan
                double lat = 41.0082, lng = 28.9784;
                
                var firstTeslimat = teslimatlar?.FirstOrDefault();
                if (firstTeslimat?.Eczane?.Latitude.HasValue == true && 
                    firstTeslimat?.Eczane?.Longitude.HasValue == true)
                {
                    lat = firstTeslimat.Eczane.Latitude.Value;
                    lng = firstTeslimat.Eczane.Longitude.Value;
                }

                // Gerçek trafik API'sini çağır
                var trafficCondition = await _trafficService.GetCurrentTrafficConditionAsync(lat, lng);
                return trafficCondition;
            }
            catch
            {
                // Fallback - eski metod
                return GetFallbackTrafficCondition(DateTime.Now);
            }
        }

        private string GetFallbackTrafficCondition(DateTime currentTime)
        {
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





        [HttpPost]
        public async Task<IActionResult> TeslimatBitir(int ihaleId)
        {
            try
            {
                var surucuId = 1; // Geçici olarak ID=1
                await _teslimatService.IhaleTeslimatlariniBitir(ihaleId, surucuId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Teslimatlar tamamlanırken bir hata oluştu." });
            }
        }

        public async Task<IActionResult> Gecmis()
        {
            try
            {
                var surucuId = 1; // Geçici olarak ID=1
                var teslimatlar = await _teslimatService.GetBySurucuIdAsync(surucuId);
                var tamamlananTeslimatlar = teslimatlar.Where(t => t.Durum == PharmaCollectV1.Core.Entities.Enums.TeslimatDurum.TeslimEdildi).ToList();
                // İhale bilgilerini topla
                var ihaleIds = tamamlananTeslimatlar.Select(t => t.IhaleId).Distinct().ToList();
                var ihaleAdlari = new Dictionary<int, string>();
                var tedarikciler = new Dictionary<int, string>();
                foreach (var ihaleId in ihaleIds)
                {
                    try
                    {
                        var ihale = await _ihaleService.GetByIdAsync(ihaleId);
                        if (ihale != null)
                        {
                            ihaleAdlari[ihaleId] = ihale.UrunAdi ?? $"İhale #{ihaleId}";
                            tedarikciler[ihaleId] = ihale.TedarikciAdi ?? "Bilinmeyen Tedarikçi";
                        }
                    }
                    catch
                    {
                        ihaleAdlari[ihaleId] = $"İhale #{ihaleId}";
                        tedarikciler[ihaleId] = "Bilinmeyen Tedarikçi";
                    }
                }
                ViewBag.IhaleAdlari = ihaleAdlari;
                ViewBag.Tedarikciler = tedarikciler;
                return View(tamamlananTeslimatlar);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Teslimat geçmişi yüklenirken bir hata oluştu.";
                return View(new List<PharmaCollectV1.BL.DTOs.TeslimatDTO>());
            }
        }
    }
} 