using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class EczaneController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly IIlceService _ilceService;
        private readonly IIhaleService _ihaleService;
       private readonly IIhaleKatilimService _ihaleKatilimService;



        public EczaneController(IEczaneService eczaneService, IIlceService ilceService, IIhaleService ihaleService,IIhaleKatilimService ıhaleKatilimService)
        {
            _eczaneService = eczaneService;
            _ilceService = ilceService;
            _ihaleService = ihaleService;
            _ihaleKatilimService = ıhaleKatilimService;
        }


        private async Task FillDropdowns(EczaneViewModel model)
        {
            var ilceler = await _ilceService.GetAllAsync();
            model.Ilceler = ilceler.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Ad }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _eczaneService.GetAllAsync();
            var models = dtos.Select(dto => new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                SahipAdSoyad = dto.SahipAdSoyad,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                TicketAdet = dto.TicketAdet,
                Bakiye = dto.Bakiye,
                IlceId = dto.IlceId,
            }).ToList();

            return View(models);
        }

        public async Task<IActionResult> Create()
        {
            var model = new EczaneViewModel();
            await FillDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EczaneViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillDropdowns(model);
                return View(model);
            }

            var dto = new EczaneDTO
            {
                EczaneAdi = model.EczaneAdi,
                SahipAdSoyad = model.SahipAdSoyad,
                Adres = model.Adres,
                Telefon = model.Telefon,
                TicketAdet = model.TicketAdet,
                Bakiye = model.Bakiye,
                IlceId = model.IlceId,
                KullaniciId = 1 // Sabit kullanıcı ID
            };

            await _eczaneService.AddAsync(dto);
            TempData["SuccessMessage"] = "Eczane başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                SahipAdSoyad = dto.SahipAdSoyad,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                TicketAdet = dto.TicketAdet,
                Bakiye = dto.Bakiye,
                IlceId = dto.IlceId,
            };

            await FillDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EczaneViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillDropdowns(model);
                return View(model);
            }

            var dto = new EczaneDTO
            {
                Id = model.Id,
                EczaneAdi = model.EczaneAdi,
                SahipAdSoyad = model.SahipAdSoyad,
                Adres = model.Adres,
                Telefon = model.Telefon,
                TicketAdet = model.TicketAdet,
                Bakiye = model.Bakiye,
                IlceId = model.IlceId,
                KullaniciId = 1 // Sabit kullanıcı ID
            };

            await _eczaneService.UpdateAsync(dto);
            TempData["SuccessMessage"] = "Eczane başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto != null)
            {
                await _eczaneService.DeleteAsync(dto);
                TempData["SuccessMessage"] = "Eczane başarıyla silindi.";
            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> KatilabilecegiIhaleler()
        {
            int eczaneId = 1;
            var eczane = await _eczaneService.GetByIdAsync(eczaneId);

            var ihaleler = await _ihaleService.GetAllAsync();
            var uygunIhaleler = ihaleler
                .Where(x => x.IlceIdList.Contains(eczane.IlceId))
                .ToList();

            return View(uygunIhaleler);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IhaleyeKatil(int ihaleId)
        {
            int eczaneId = 1; // Login sonrası dinamik olacak
            var eczane = await _eczaneService.GetByIdAsync(eczaneId);

            if (eczane.TicketAdet < 1)
            {
                TempData["ErrorMessage"] = "İhaleye katılmak için yeterli ticket'ınız yok.";
                return RedirectToAction("KatilabilecegiIhaleler");
            }

            try
            {
                await _ihaleKatilimService.IhaleyeKatilAsync(eczaneId, ihaleId);

                // Ticket 1 azaltılır
                eczane.TicketAdet -= 1;
                await _eczaneService.UpdateAsync(eczane);

                TempData["SuccessMessage"] = "İhaleye başarıyla katıldınız. 1 ticket eksildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hata oluştu: {ex.Message}";
            }

            return RedirectToAction("KatilabilecegiIhaleler");
        }
        public async Task<IActionResult> KatildigiIhaleler()
        {
            int eczaneId = 1; // login sistemi gelince dinamik yapılacak

            var katilimlar = await _ihaleKatilimService.GetByEczaneIdAsync(eczaneId);
            var ihaleler = await _ihaleService.GetAllAsync();

            var viewModel = katilimlar.Select(katilim =>
            {
                var ihale = ihaleler.FirstOrDefault(i => i.Id == katilim.IhaleId);
                return new KatildigiIhaleViewModel
                {
                    IhaleId = katilim.IhaleId,
                    UrunAdi = ihale?.UrunAdi,
                    HedefMiktar = ihale?.HedefMiktar ?? 0,
                    PiyasaFiyati = ihale?.PiyasaFiyati ?? 0,
                    UrunIhaleFiyati = ihale?.UrunIhaleFiyati ?? 0,
                    BaslangicTarihi = ihale?.BaslangicTarihi ?? DateTime.MinValue,
                    BitisTarihi = ihale?.BitisTarihi ?? DateTime.MinValue,
                    TedarikciAdi = ihale?.TedarikciAdi
                };
            }).ToList();

            return View(viewModel);
        }




    }
}
