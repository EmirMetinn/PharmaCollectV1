using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class EczaneDashboardController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly IIhaleService _ihaleService;

        public EczaneDashboardController(IEczaneService eczaneService, IIhaleService ihaleService)
        {
            _eczaneService = eczaneService;
            _ihaleService = ihaleService;
        }

        public async Task<IActionResult> Index()
        {
            int eczaneId = 1; // Giriş yapmış eczanenin ID’si burada dinamik olacak

            var eczane = await _eczaneService.GetByIdAsync(eczaneId);
            var ihaleler = await _ihaleService.GetAllAsync();

            var uygunIhaleler = ihaleler
                .Where(x => x.IlceIdList.Contains(eczane.IlceId))
                .ToList();

            var viewModel = new EczaneDashboardViewModel
            {
                EczaneAdi = eczane.EczaneAdi,
                Bakiye = eczane.Bakiye,
                TicketAdet = eczane.TicketAdet,
                KatilabilecegiIhaleSayisi = uygunIhaleler.Count,
                SonIhaleler = uygunIhaleler
                    .OrderByDescending(x => x.BaslangicTarihi)
                    .Take(5)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}
