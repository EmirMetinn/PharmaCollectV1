using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class KarHesaplamaController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new KarHesaplamaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(KarHesaplamaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Kar hesaplama
            decimal birimKar = model.PiyasaFiyati - model.IhaleFiyati;
            model.ToplamKar = birimKar * model.Adet;

            return View(model);
        }
    }
}
