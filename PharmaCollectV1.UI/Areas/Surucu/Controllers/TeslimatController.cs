using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using PharmaCollectV1.UI.Areas.Surucu.Views.Models;

namespace PharmaCollectV1.UI.Areas.Surucu.Controllers
{
    [Area("Surucu")]
    internal class TeslimatController : Controller
    {
        private readonly ITeslimatService _teslimatService;
        private readonly IIhaleService _ihaleService;
        private readonly RotaOptimizasyonService _rotaOptimizasyonService;

        public TeslimatController(
            ITeslimatService teslimatService,
            IIhaleService ihaleService,
            RotaOptimizasyonService rotaOptimizasyonService)
        {
            _teslimatService = teslimatService;
            _ihaleService = ihaleService;
            _rotaOptimizasyonService = rotaOptimizasyonService;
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
                return View(viewModelList);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Rota oluşturulurken bir hata oluştu.";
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