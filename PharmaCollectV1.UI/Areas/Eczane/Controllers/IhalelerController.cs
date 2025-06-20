using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class IhalelerController : Controller
    {
        private readonly IIhaleService _ihaleService;
        private readonly IIhaleKatilimService _ihaleKatilimService;
        private readonly IEczaneService _eczaneService;

        public IhalelerController(IIhaleService ihaleService, IIhaleKatilimService ihaleKatilimService, IEczaneService eczaneService)
        {
            _ihaleService = ihaleService;
            _ihaleKatilimService = ihaleKatilimService;
            _eczaneService = eczaneService;
        }

        // Katılabileceği ihaleler listesi
        public async Task<IActionResult> KatilabilecegiIhaleler()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var ihaleler = await _ihaleService.GetAvailableIhalelerAsync(eczaneId);
                var model = new IhalelerViewModel
                {
                    KatilabilecegiIhaleler = ihaleler
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "İhaleler yüklenirken bir hata oluştu.";
                return View(new IhalelerViewModel());
            }
        }

        // Katıldığı ihaleler listesi
        public async Task<IActionResult> KatildigiIhaleler()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var katilimlar = await _ihaleKatilimService.GetByEczaneIdAsync(eczaneId);
                var model = new IhalelerViewModel
                {
                    KatildigiIhaleler = katilimlar
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Katıldığınız ihaleler yüklenirken bir hata oluştu.";
                return View(new IhalelerViewModel());
            }
        }

        // İhale detayları
        public async Task<IActionResult> IhaleDetay(int id)
        {
            try
            {
                var ihale = await _ihaleService.GetByIdAsync(id);
                if (ihale == null)
                {
                    TempData["ErrorMessage"] = "İhale bulunamadı.";
                    return RedirectToAction("KatilabilecegiIhaleler");
                }

                var model = new IhaleDetayViewModel
                {
                    Ihale = ihale,
                    EczaneId = 1 // Giriş yapan eczane (dinamik olacak)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "İhale detayları yüklenirken bir hata oluştu.";
                return RedirectToAction("KatilabilecegiIhaleler");
            }
        }

        // İhaleye katılma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IhaleKatil(int ihaleId, decimal teklifFiyati)
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var result = await _ihaleKatilimService.KatilAsync(ihaleId, eczaneId, teklifFiyati);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "İhaleye başarıyla katıldınız.";
                }
                else
                {
                    TempData["ErrorMessage"] = "İhaleye katılırken bir hata oluştu.";
                }

                return RedirectToAction("IhaleDetay", new { id = ihaleId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "İhaleye katılırken bir hata oluştu.";
                return RedirectToAction("IhaleDetay", new { id = ihaleId });
            }
        }
    }
} 