using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class TalepController : Controller
    {
        private readonly IEczaneTalepService _eczaneTalepService;
        private readonly IUrunService _urunService;
        private readonly IEczaneService _eczaneService;

        public TalepController(IEczaneTalepService eczaneTalepService, IUrunService urunService, IEczaneService eczaneService)
        {
            _eczaneTalepService = eczaneTalepService;
            _urunService = urunService;
            _eczaneService = eczaneService;
        }

        // Talep oluşturma ve listeleme
        public async Task<IActionResult> Index(int eczaneId = 1)
        {
            try
            {
                /*int eczaneId = 1;*/ // Giriş yapan eczane (dinamik olacak)
                
                var talepler = await _eczaneTalepService.GetByEczaneIdAsync(eczaneId);
                var model = new TalepViewModel
                {
                    Talepler = talepler,
                    YeniTalep = new EczaneTalepDTO()
                };

                await FillUrunDropdown(model);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Talepler yüklenirken bir hata oluştu.";
                return View(new TalepViewModel());
            }
        }

        // Yeni talep oluşturma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepOlustur(TalepViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await ReloadIndexData(model);
                return View("Index", model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                model.YeniTalep.EczaneId = eczaneId;
                model.YeniTalep.TalepTarihi = DateTime.Now;
                model.YeniTalep.Durum = "Beklemede"; // Varsayılan durum

                await _eczaneTalepService.AddAsync(model.YeniTalep);
                TempData["SuccessMessage"] = "Talep başarıyla oluşturuldu.";
                
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Talep oluşturulurken bir hata oluştu.";
                await ReloadIndexData(model);
                return View("Index", model);
            }
        }

        // Talep iptal etme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepIptal(int id)
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var talep = await _eczaneTalepService.GetByIdAsync(id);
                if (talep == null || talep.EczaneId != eczaneId)
                {
                    TempData["ErrorMessage"] = "Bu talebi iptal etme yetkiniz yok.";
                    return RedirectToAction("Index");
                }

                talep.Durum = "İptal Edildi";
                await _eczaneTalepService.UpdateAsync(talep);
                
                TempData["SuccessMessage"] = "Talep başarıyla iptal edildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Talep iptal edilirken bir hata oluştu.";
            }

            return RedirectToAction("Index");
        }

        // Yardımcı metodlar
        private async Task FillUrunDropdown(TalepViewModel model)
        {
            try
            {
                var urunler = await _urunService.GetAllAsync();
                model.Urunler = urunler.Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = $"{u.Ad} ({u.MarkaAdi})"
                }).ToList();
            }
            catch (Exception)
            {
                model.Urunler = new List<SelectListItem>();
            }
        }

        private async Task ReloadIndexData(TalepViewModel model)
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                model.Talepler = await _eczaneTalepService.GetByEczaneIdAsync(eczaneId);
                await FillUrunDropdown(model);
            }
            catch (Exception)
            {
                model.Talepler = new List<EczaneTalepDTO>();
                model.Urunler = new List<SelectListItem>();
            }
        }
    }
} 