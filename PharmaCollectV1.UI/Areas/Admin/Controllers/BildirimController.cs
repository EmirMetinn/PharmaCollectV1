using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Hubs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BildirimController : Controller
    {
        private readonly IBildirimService _bildirimService;
        private readonly IHubContext<BildirimHub> _hubContext;
        private readonly IEczaneService _eczaneService;

        public BildirimController(IBildirimService bildirimService, IHubContext<BildirimHub> hubContext, IEczaneService eczaneService)
        {
            _bildirimService = bildirimService;
            _hubContext = hubContext;
            _eczaneService = eczaneService;
        }

        // Admin bildirim gönderme sayfası
        public async Task<IActionResult> Index()
        {
            var eczaneler = await _eczaneService.GetAllAsync();
            var viewModel = new AdminBildirimViewModel
            {
                Eczaneler = eczaneler.Select(e => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.EczaneAdi  // Doğru property adı
                }).ToList()
            };
            return View(viewModel);
        }

        // Bildirim gönderme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BildirimGonder(AdminBildirimViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var eczaneler = await _eczaneService.GetAllAsync();
                model.Eczaneler = eczaneler.Select(e => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.EczaneAdi  // Doğru property adı
                }).ToList();
                return View("Index", model);
            }

            try
            {
                // Tüm eczanelere mi yoksa belirli eczaneye mi?
                if (model.TumEczaneler)
                {
                    // Tüm eczanelere gönder
                    var tumEczaneler = await _eczaneService.GetAllAsync();
                    foreach (var eczane in tumEczaneler)
                    {
                        var bildirimDto = new BildirimDTO
                        {
                            EczaneId = eczane.Id,
                            Baslik = model.Baslik,
                            Icerik = model.Icerik,
                            Tarih = DateTime.Now,
                            OkunduMu = false
                        };
                        await _bildirimService.AddAsync(bildirimDto);
                    }

                    // SignalR ile tüm eczanelere canlı bildirim gönder
                    await _hubContext.Clients.All.SendAsync("YeniBildirim", new { 
                        baslik = model.Baslik, 
                        icerik = model.Icerik,
                        tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                        tip = "admin" // Admin gönderdiği için
                    });

                    TempData["SuccessMessage"] = "Bildirim tüm eczanelere başarıyla gönderildi!";
                }
                else if (model.SeciliEczaneId.HasValue)
                {
                    // Belirli eczaneye gönder
                    var bildirimDto = new BildirimDTO
                    {
                        EczaneId = model.SeciliEczaneId.Value,
                        Baslik = model.Baslik,
                        Icerik = model.Icerik,
                        Tarih = DateTime.Now,
                        OkunduMu = false
                    };
                    await _bildirimService.AddAsync(bildirimDto);

                    // SignalR ile belirli eczaneye canlı bildirim gönder
                    // Not: Gerçek uygulamada kullanıcı ID'si ile eşleştirilecek
                    await _hubContext.Clients.All.SendAsync("YeniBildirim", new { 
                        baslik = model.Baslik, 
                        icerik = model.Icerik,
                        tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                        eczaneId = model.SeciliEczaneId.Value,
                        tip = "admin" // Admin gönderdiği için
                    });

                    var eczane = await _eczaneService.GetByIdAsync(model.SeciliEczaneId.Value);
                    TempData["SuccessMessage"] = $"Bildirim {eczane.EczaneAdi} eczanesine başarıyla gönderildi!";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bildirim gönderilirken bir hata oluştu: " + ex.Message;
                var eczaneler = await _eczaneService.GetAllAsync();
                model.Eczaneler = eczaneler.Select(e => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.EczaneAdi  // Doğru property adı
                }).ToList();
                return View("Index", model);
            }
        }
    }
} 