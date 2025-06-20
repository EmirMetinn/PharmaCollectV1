using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class GecmisIslemlerController : Controller
    {
        private readonly IBakiyeIslemService _bakiyeIslemService;
        private readonly IOdemeGecmisiService _odemeGecmisiService;
        private readonly IEczaneService _eczaneService;

        public GecmisIslemlerController(IBakiyeIslemService bakiyeIslemService, IOdemeGecmisiService odemeGecmisiService, IEczaneService eczaneService)
        {
            _bakiyeIslemService = bakiyeIslemService;
            _odemeGecmisiService = odemeGecmisiService;
            _eczaneService = eczaneService;
        }

        // Bakiye yükleme sayfası
        public async Task<IActionResult> BakiyeYukle()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var model = new BakiyeYukleViewModel
                {
                    EczaneId = eczaneId,
                    BakiyeIslemleri = await _bakiyeIslemService.GetByEczaneIdAsync(eczaneId)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bakiye işlemleri yüklenirken bir hata oluştu.";
                return View(new BakiyeYukleViewModel());
            }
        }

        // Bakiye yükleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BakiyeYukle(BakiyeYukleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await ReloadBakiyeData(model);
                return View(model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var bakiyeIslem = new BakiyeIslemDTO
                {
                    EczaneId = eczaneId,
                    Miktar = model.YuklenecekMiktar,
                    IslemTuru = new IslemTuruDTO { IslemAdi="Bakiye Yükleme"},
                    IslemTarihi = DateTime.Now,
                    Aciklama = model.Aciklama ?? "Bakiye yükleme işlemi"
                };

                await _bakiyeIslemService.AddAsync(bakiyeIslem);
                TempData["SuccessMessage"] = "Bakiye başarıyla yüklendi.";
                
                return RedirectToAction("BakiyeYukle");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bakiye yüklenirken bir hata oluştu.";
                await ReloadBakiyeData(model);
                return View(model);
            }
        }

        // Satın alım geçmişi
        public async Task<IActionResult> SatinAlim()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var odemeGecmisi = await _odemeGecmisiService.GetByEczaneIdAsync(eczaneId); 
                var model = new SatinAlimGecmisiViewModel
                {
                    EczaneId = eczaneId,
                    SatinAlimlar = odemeGecmisi.Where(o => o.IslemTuru == "Satın Alım").ToList(),
                    ToplamHarcama = odemeGecmisi.Where(o => o.IslemTuru == "Satın Alım").Sum(o => o.Tutar)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satın alım geçmişi yüklenirken bir hata oluştu.";
                return View(new SatinAlimGecmisiViewModel());
            }
        }

        // Genel işlem geçmişi
        public async Task<IActionResult> Index()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var bakiyeIslemleri = await _bakiyeIslemService.GetByEczaneIdAsync(eczaneId);
                var odemeGecmisi = await _odemeGecmisiService.GetByEczaneIdAsync(eczaneId);
                
                var model = new GecmisIslemlerViewModel
                {
                    EczaneId = eczaneId,
                    BakiyeIslemleri = bakiyeIslemleri,
                    OdemeGecmisi = odemeGecmisi
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "İşlem geçmişi yüklenirken bir hata oluştu.";
                return View(new GecmisIslemlerViewModel());
            }
        }

        // Yardımcı metodlar
        private async Task ReloadBakiyeData(BakiyeYukleViewModel model)
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                model.BakiyeIslemleri = await _bakiyeIslemService.GetByEczaneIdAsync(eczaneId);
            }
            catch (Exception)
            {
                model.BakiyeIslemleri = new List<BakiyeIslemDTO>();
            }
        }
    }
} 