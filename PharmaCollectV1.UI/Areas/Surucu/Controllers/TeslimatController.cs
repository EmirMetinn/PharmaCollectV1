using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using PharmaCollectV1.UI.Areas.Surucu.Views.Models;
using Microsoft.Extensions.Configuration;

namespace PharmaCollectV1.UI.Areas.Surucu.Controllers
{
    [Area("Surucu")]
    public class TeslimatController : Controller
    {
        private readonly ITeslimatService _teslimatService;
        private readonly IIhaleService _ihaleService;
        private readonly RotaOptimizasyonService _rotaOptimizasyonService;
        private readonly IConfiguration _configuration;

        public TeslimatController(
            ITeslimatService teslimatService,
            IIhaleService ihaleService,
            RotaOptimizasyonService rotaOptimizasyonService,
            IConfiguration configuration)
        {
            _teslimatService = teslimatService;
            _ihaleService = ihaleService;
            _rotaOptimizasyonService = rotaOptimizasyonService;
            _configuration = configuration;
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
    }
} 