using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class TeslimatlarController : Controller
    {
        private readonly ITeslimatService _teslimatService;
        private readonly IEczaneService _eczaneService;

        public TeslimatlarController(ITeslimatService teslimatService, IEczaneService eczaneService)
        {
            _teslimatService = teslimatService;
            _eczaneService = eczaneService;
        }

        public async Task<IActionResult> Index()
        {
            int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
            
            try
            {
                var teslimatlar = await _teslimatService.GetByEczaneIdAsync(eczaneId);
                return View(teslimatlar);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Teslimatlar yüklenirken bir hata oluştu.";
                return View(new List<TeslimatDTO>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TeslimatOnayla(int teslimatId)
        {
            try
            {
                await _teslimatService.TeslimatDurumunuGuncelle(teslimatId, "TeslimEdildi");
                TempData["SuccessMessage"] = "Teslimat başarıyla onaylandı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Teslimat onaylanırken bir hata oluştu.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            try
            {
                var teslimat = await _teslimatService.GetByIdAsync(id);
                if (teslimat == null)
                {
                    TempData["ErrorMessage"] = "Teslimat bulunamadı.";
                    return RedirectToAction("Index");
                }

                return View(teslimat);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Teslimat detayları yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }
    }
} 