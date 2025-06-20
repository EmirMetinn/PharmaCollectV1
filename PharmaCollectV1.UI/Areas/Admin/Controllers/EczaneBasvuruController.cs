using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;
using System.Threading.Tasks;
using System.Linq;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class EczaneBasvuruController : Controller
    {
        private readonly IEczaneService _eczaneService;

        public EczaneBasvuruController(IEczaneService eczaneService)
        {
            _eczaneService = eczaneService;
        }

        // Sadece bekleyen eczane başvurularını listele (OnaylandiMi = false)
        public async Task<IActionResult> Index()
        {
            try
            {
                var pendingDTOs = await _eczaneService.GetPendingBasvurularAsync(); 
                
                // EczaneDTO'ları EczaneDetayViewModel'e çevir
                var viewModels = pendingDTOs.Select(dto => new EczaneDetayViewModel
                {
                    Eczane = dto
                }).ToList();
                
                return View(viewModels);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = $"Başvurular yüklenirken hata: {ex.Message}";
                return View(new List<EczaneDetayViewModel>());
            }
        }

        // Eczane başvurusunu onayla
        [HttpPost]
        public async Task<IActionResult> Onayla(int id)
        {
            try
            {
                await _eczaneService.OnaylaAsync(id);
                TempData["SuccessMessage"] = "Eczane başvurusu onaylandı.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = $"Onay işlemi başarısız: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        // Eczane başvurusunu reddet (isteğe bağlı, burada sadece sil)
        [HttpPost]
        public async Task<IActionResult> Reddet(int id)
        {
            try
            {
                await _eczaneService.ReddetAsync(id);
                TempData["SuccessMessage"] = "Eczane başvurusu reddedildi.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = $"Reddetme işlemi başarısız: {ex.Message}";
            }
            return RedirectToAction("Index");
        }
    }
} 