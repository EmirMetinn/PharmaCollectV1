using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.BL.Interfaces;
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

        public TeslimatController(
            ITeslimatService teslimatService,
            IIhaleService ihaleService,
            RotaOptimizasyonService rotaOptimizasyonService,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _teslimatService = teslimatService;
            _ihaleService = ihaleService;
            _rotaOptimizasyonService = rotaOptimizasyonService;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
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
                    EczaneAdi = dto.Eczane?.EczaneAdi,
                    Adres = dto.Eczane?.Adres,
                    Telefon = dto.Eczane?.Telefon,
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
                
                var viewModelList = dtoList.Select(dto => new TeslimatViewModel
                {
                    Id = dto.Id,
                    EczaneAdi = dto.Eczane?.EczaneAdi ?? "Bilinmeyen Eczane",
                    Adres = dto.Eczane?.Adres ?? "Adres bilgisi yok",
                    Telefon = dto.Eczane?.Telefon ?? "Telefon bilgisi yok",
                    TeslimatTarihi = dto.TeslimatTarihi,
                    Durum = dto.Durum.ToString()
                }).ToList();
                
                // Rota optimizasyonu yap
                viewModelList = OptimizeRoute(viewModelList);
                
                // API anahtarlarını ViewBag'e ekle
                ViewBag.GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"];
                ViewBag.GeminiApiKey = _configuration["GeminiAI:ApiKey"];
                
                return View(viewModelList);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = $"Rota oluşturulurken bir hata oluştu: {ex.Message}";
                return View(new List<TeslimatViewModel>());
            }
        }

        // Teslimat noktalarını optimize et
        private List<TeslimatViewModel> OptimizeRoute(List<TeslimatViewModel> teslimatlar)
        {
            // Basit bir örnek: Teslimatları ID'ye göre sırala
            // Gerçek bir uygulamada mesafeye göre optimizasyon yapılmalı
            return teslimatlar.OrderBy(t => t.Id).ToList();
        }

        [HttpPost]
        public async Task<IActionResult> GetGeminiAIRecommendations()
        {
            try
            {
                string apiKey = _configuration["GeminiAI:ApiKey"];
                string baseUrl = _configuration["GeminiAI:BaseUrl"];
                
                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(baseUrl))
                {
                    return Json(new { success = false, message = "API yapılandırması eksik." });
                }
                
                // Gemini AI'ya gönderilecek istek
                var request = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new
                                {
                                    text = "Bir ilaç teslimat sürücüsüne verilecek 3 önemli öneri yaz. Her öneri bir cümle olsun. Öneriler trafik, hava durumu, zaman yönetimi ve teslimat verimliliği ile ilgili olabilir. Önerileri HTML formatında döndür, her öneri için <strong> etiketi kullan ve önerileri <br><br> ile ayır."
                                }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        maxOutputTokens = 200
                    }
                };
                
                // API isteği gönder
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);
                
                var response = await _httpClient.PostAsync(baseUrl, content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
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
                    return Json(new { success = false, message = "AI önerileri alınamadı." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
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
                
                // İhale bilgilerini topla
                var ihaleIds = teslimatlar.Select(t => t.IhaleId).Distinct().ToList();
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
                        // İhale bilgisi alınamazsa varsayılan değerler kullan
                        ihaleAdlari[ihaleId] = $"İhale #{ihaleId}";
                        tedarikciler[ihaleId] = "Bilinmeyen Tedarikçi";
                    }
                }
                
                // ViewBag'e ekle
                ViewBag.IhaleAdlari = ihaleAdlari;
                ViewBag.Tedarikciler = tedarikciler;
                
                return View(teslimatlar);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Teslimat geçmişi yüklenirken bir hata oluştu.";
                return View(new List<PharmaCollectV1.BL.DTOs.TeslimatDTO>());
            }
        }
    }
} 