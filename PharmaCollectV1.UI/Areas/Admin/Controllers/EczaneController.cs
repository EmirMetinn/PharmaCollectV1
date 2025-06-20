using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;
using System.Threading.Tasks;
using System.Linq;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EczaneController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly IBakiyeIslemService _bakiyeIslemService;
        private readonly IOdemeGecmisiService _odemeGecmisiService;
        private readonly IIhaleKatilimService _ihaleKatilimService;
        private readonly IIlceService _ilceService;

        public EczaneController(
            IEczaneService eczaneService,
            IBakiyeIslemService bakiyeIslemService,
            IOdemeGecmisiService odemeGecmisiService,
            IIhaleKatilimService ihaleKatilimService,
            IIlceService ilceService)
        {
            _eczaneService = eczaneService;
            _bakiyeIslemService = bakiyeIslemService;
            _odemeGecmisiService = odemeGecmisiService;
            _ihaleKatilimService = ihaleKatilimService;
            _ilceService = ilceService;
        }

        // Onaylı eczaneleri listele
        public async Task<IActionResult> Index()
        {
            try
            {
                var tumEczaneler = await _eczaneService.GetAllAsync();
                var onayliEczaneler = tumEczaneler.Where(e => e.OnaylandiMi).ToList();
                
                return View(onayliEczaneler);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Eczane listesi yüklenirken bir hata oluştu.";
                return View(new List<EczaneDTO>());
            }
        }

        // Eczane detayları
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return RedirectToAction("Index");
                }

                // Şimdilik sadece eczane bilgisiyle basit view model
                var viewModel = new EczaneDetayViewModel
                {
                    Eczane = eczane,
                    BakiyeIslemleri = new List<BakiyeIslemDTO>(),
                    OdemeGecmisi = new List<OdemeGecmisiDTO>(),
                    IhaleKatilimlari = new List<IhaleKatilimDTO>()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Eczane detayları yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // Eczane düzenle (GET)
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return RedirectToAction("Index");
                }

                // İlçe listelerini ViewBag'e ekle
                ViewBag.Ilceler = await _ilceService.GetAllAsync();

                return View(eczane);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Eczane bilgileri yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // Eczane düzenle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EczaneDTO eczaneDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // İlçe listelerini tekrar yükle
                    ViewBag.Ilceler = await _ilceService.GetAllAsync();
                    return View(eczaneDto);
                }

                await _eczaneService.UpdateAsync(eczaneDto);
                TempData["SuccessMessage"] = "Eczane bilgileri başarıyla güncellendi.";
                return RedirectToAction("Details", new { id = eczaneDto.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Eczane güncellenirken bir hata oluştu.";
                // İlçe listelerini tekrar yükle
                ViewBag.Ilceler = await _ilceService.GetAllAsync();
                return View(eczaneDto);
            }
        }

        // Eczane sil (GET)
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return RedirectToAction("Index");
                }

                return View(eczane);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Eczane bilgileri yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // Eczane sil (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane != null)
                {
                    await _eczaneService.DeleteAsync(eczane.Id);
                    TempData["SuccessMessage"] = "Eczane başarıyla silindi.";
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Eczane silinirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        // Eczane onayını kaldır
        [HttpPost]
        public async Task<IActionResult> OnayiKaldir(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane != null)
                {
                    eczane.OnaylandiMi = false;
                    await _eczaneService.UpdateAsync(eczane);
                    TempData["SuccessMessage"] = "Eczane onayı kaldırıldı.";
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Onay kaldırılırken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        // Eczane bakiye işlemleri
        public async Task<IActionResult> BakiyeIslemleri(int id)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return RedirectToAction("Index");
                }

                var bakiyeIslemleri = (await _bakiyeIslemService.GetAllAsync()).Where(b => b.EczaneId == id).ToList();
                
                ViewBag.EczaneAdi = eczane.EczaneAdi;
                ViewBag.EczaneId = id;
                
                return View(bakiyeIslemleri);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bakiye işlemleri yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // İlçeleri getir
        [HttpGet]
        public async Task<IActionResult> GetIlceler()
        {
            try
            {
                var ilceler = await _ilceService.GetAllAsync();
                return Json(ilceler);
            }
            catch (Exception)
            {
                return Json(new List<IlceDTO>());
            }
        }
    }
} 