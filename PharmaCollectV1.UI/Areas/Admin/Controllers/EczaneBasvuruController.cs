using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;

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

        // Onay bekleyen eczaneleri listele
        public async Task<IActionResult> Index()
        {
            var pending = await _eczaneService.GetPendingBasvurularAsync(); // OnaylandiMi == false
            return View(pending);
        }

        // Eczane başvurusunu onayla
        [HttpPost]
        public async Task<IActionResult> Onayla(int id)
        {
            await _eczaneService.OnaylaAsync(id);
            TempData["SuccessMessage"] = "Eczane başvurusu onaylandı.";
            return RedirectToAction("Index");
        }

        // Eczane başvurusunu reddet (isteğe bağlı, burada sadece sil)
        [HttpPost]
        public async Task<IActionResult> Reddet(int id)
        {
            await _eczaneService.ReddetAsync(id);
            TempData["SuccessMessage"] = "Eczane başvurusu reddedildi.";
            return RedirectToAction("Index");
        }
    }
} 