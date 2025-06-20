using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class ProfilController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly IPremiumUyelikService _premiumUyelikService;
        private readonly IBakiyeIslemService _bakiyeIslemService;

        public ProfilController(IEczaneService eczaneService, IPremiumUyelikService premiumUyelikService, IBakiyeIslemService bakiyeIslemService)
        {
            _eczaneService = eczaneService;
            _premiumUyelikService = premiumUyelikService;
            _bakiyeIslemService = bakiyeIslemService;
        }

        // Profil sayfası
        public async Task<IActionResult> Profile()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var eczane = await _eczaneService.GetByIdAsync(eczaneId);
                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bilgileri bulunamadı.";
                    return RedirectToAction("Index", "EczaneDashboard");
                }

                var model = new ProfileViewModel
                {
                    Id = eczane.Id,
                    EczaneAdi = eczane.EczaneAdi,
                    SahipAdSoyad = eczane.SahipAdSoyad,
                    Adres = eczane.Adres,
                    Telefon = eczane.Telefon,
                    TicketAdet = eczane.TicketAdet,
                    Bakiye = eczane.Bakiye,
                    IlceAdi = eczane.IlceAdi ?? "",
                    UyelikTarihi = eczane.CreatedDate,
                    PremiumAktifMi = await GetPremiumUyelikAsync(eczaneId) != null
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Profil bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Index", "EczaneDashboard");
            }
        }

        // Profil güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                if (model.Id != eczaneId)
                {
                    TempData["ErrorMessage"] = "Yetkiniz yok.";
                    return View(model);
                }

                var eczane = await _eczaneService.GetByIdAsync(eczaneId);
                if (eczane != null)
                {
                    eczane.EczaneAdi = model.EczaneAdi;
                    eczane.SahipAdSoyad = model.SahipAdSoyad;
                    eczane.Adres = model.Adres;
                    eczane.Telefon = model.Telefon;
                    
                    await _eczaneService.UpdateAsync(eczane);
                    TempData["SuccessMessage"] = "Profil bilgileri başarıyla güncellendi.";
                }
                
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Profil güncellenirken bir hata oluştu.";
                return View(model);
            }
        }

        // Premium üyelik sayfası
        public async Task<IActionResult> PremiumOl()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var mevcutUyelik = await GetPremiumUyelikAsync(eczaneId);
                var model = new PremiumUyelikViewModel
                {
                    EczaneId = eczaneId,
                    MevcutUyelik = mevcutUyelik,
                    MevcutBakiye = await GetMevcutBakiyeAsync(eczaneId)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Premium üyelik bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Profile");
            }
        }

        // Premium üyelik satın alma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PremiumSatinAl(string paketTuru)
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var result = await _premiumUyelikService.SatinAlAsync(eczaneId, paketTuru);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "Premium üyelik başarıyla satın alındı.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Premium üyelik satın alınırken bir hata oluştu.";
                }

                return RedirectToAction("PremiumOl");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Premium üyelik satın alınırken bir hata oluştu.";
                return RedirectToAction("PremiumOl");
            }
        }

        // Ticket satın alma sayfası
        public async Task<IActionResult> TicketSatinAl()
        {
            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var model = new TicketSatinAlViewModel
                {
                    EczaneId = eczaneId,
                    MevcutBakiye = await GetMevcutBakiyeAsync(eczaneId)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ticket satın alma sayfası yüklenirken bir hata oluştu.";
                return RedirectToAction("Profile");
            }
        }

        // Ticket satın alma işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TicketSatinAl(TicketSatinAlViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.MevcutBakiye = await GetMevcutBakiyeAsync(model.EczaneId);
                return View(model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                // Ticket satın alma işlemi burada yapılacak
                // Bu genellikle bir payment service veya ticket service ile yapılır
                
                TempData["SuccessMessage"] = "Ticket başarıyla satın alındı.";
                return RedirectToAction("TicketSatinAl");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ticket satın alınırken bir hata oluştu.";
                model.MevcutBakiye = await GetMevcutBakiyeAsync(model.EczaneId);
                return View(model);
            }
        }

        // Yardımcı metodlar
        private async Task<PremiumUyelikDTO?> GetPremiumUyelikAsync(int eczaneId)
        {
            try
            {
                return await _premiumUyelikService.GetByEczaneIdAsync(eczaneId);
            }
            catch
            {
                return null;
            }
        }

        private async Task<decimal> GetMevcutBakiyeAsync(int eczaneId)
        {
            try
            {
                var bakiyeIslemleri = await _bakiyeIslemService.GetByEczaneIdAsync(eczaneId);
                return bakiyeIslemleri.Sum(b => b.Miktar);
            }
            catch
            {
                return 0;
            }
        }
    }
} 