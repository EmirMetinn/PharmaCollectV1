using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Hubs;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    public class BildirimController : Controller
    {
        private readonly IBildirimService _bildirimService;
        private readonly IHubContext<BildirimHub> _hubContext;

        public BildirimController(IBildirimService bildirimService, IHubContext<BildirimHub> hubContext)
        {
            _bildirimService = bildirimService;
            _hubContext = hubContext;
        }
        
        public async Task<IActionResult> Oku(int id)
        {
            await _bildirimService.OkunduYapAsync(id);
            return RedirectToAction("Index", "EczaneDashboard", new { area = "Eczane" });
        }

        public async Task<IActionResult> Index()
        {
            int eczaneId = 1;
            var bildirimler = await _bildirimService.GetByEczaneIdAsync(eczaneId);
            return View(bildirimler);
        }

        public async Task<IActionResult> YeniBildirim()
        {
            var dto = new BildirimDTO
            {
                EczaneId = 1,
                Baslik = "Yeni İhale!",
                Icerik = "Yeni bir ihale yayınlandı.",
                Tarih = DateTime.Now,
                OkunduMu = false
            };

            await _bildirimService.AddAsync(dto);
            await _hubContext.Clients.All.SendAsync("BildirimAl", dto.Icerik);

            return RedirectToAction("Index");
        }

        // AJAX ile bildirim listesini güncelleme için partial view döndüren action
        public async Task<IActionResult> Partial()
        {
            int eczaneId = 1; // Şimdilik sabit
            var bildirimler = await _bildirimService.GetByEczaneIdAsync(eczaneId);
            return PartialView("_BildirimListesiPartial", bildirimler);
        }

        // Bildirim sayısı için ayrı bir action
        public async Task<IActionResult> BildirimSayisiPartial()
        {
            int eczaneId = 1; // Şimdilik sabit
            var bildirimler = await _bildirimService.GetByEczaneIdAsync(eczaneId);
            int okunmamisSayisi = bildirimler.Where(x => !x.OkunduMu).Count();
            return PartialView("_BildirimSayisiPartial", okunmamisSayisi);
        }
    }
}
