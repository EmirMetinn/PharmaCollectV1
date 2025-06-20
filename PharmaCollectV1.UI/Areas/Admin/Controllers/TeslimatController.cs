using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeslimatController : Controller
    {
        private readonly ITeslimatService _teslimatService;
        private readonly ISistemLogService _sistemLogService;
        private readonly IIhaleKatilimService _ihaleKatilimService;
        private readonly ISurucuService _surucuService;

        public TeslimatController(
            ITeslimatService teslimatService, 
            ISistemLogService sistemLogService,
            IIhaleKatilimService ihaleKatilimService,
            ISurucuService surucuService)
        {
            _teslimatService = teslimatService;
            _sistemLogService = sistemLogService;
            _ihaleKatilimService = ihaleKatilimService;
            _surucuService = surucuService;
        }

        public async Task<IActionResult> Index()
        {
            var teslimatDtos = await _teslimatService.GetAllAsync();
            var teslimatViewModels = teslimatDtos.Select(dto => new TeslimatViewModel
            {
                Id = dto.Id,
                TeslimEdildiMi = dto.TeslimEdildiMi,
                TeslimatTarihi = dto.TeslimatTarihi,
                OlusturulmaTarihi = dto.OlusturulmaTarihi,
                Durum = dto.Durum,
                IhaleKatilimId = dto.IhaleKatilimId,
                SurucuId = dto.SurucuId,
                EczaneAdi = dto.EczaneAdi,
                SurucuAdSoyad = dto.SurucuAdSoyad,
                DurumAdi = dto.Durum.ToString()
            }).ToList();

            return View(teslimatViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var teslimatDto = await _teslimatService.GetByIdAsync(id);
            if (teslimatDto == null)
            {
                return NotFound();
            }

            var viewModel = new TeslimatViewModel
            {
                Id = teslimatDto.Id,
                TeslimEdildiMi = teslimatDto.TeslimEdildiMi,
                TeslimatTarihi = teslimatDto.TeslimatTarihi,
                OlusturulmaTarihi = teslimatDto.OlusturulmaTarihi,
                Durum = teslimatDto.Durum,
                IhaleKatilimId = teslimatDto.IhaleKatilimId,
                SurucuId = teslimatDto.SurucuId,
                EczaneAdi = teslimatDto.EczaneAdi,
                SurucuAdSoyad = teslimatDto.SurucuAdSoyad,
                DurumAdi = teslimatDto.Durum.ToString()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new TeslimatViewModel
            {
                TeslimatTarihi = DateTime.Now,
                OlusturulmaTarihi = DateTime.Now,
                Durum = TeslimatDurum.Hazirlaniyor
            };

            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeslimatViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await PopulateDropdownLists(viewModel);
                    TempData["ErrorMessage"] = "Validation hatası: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return View(viewModel);
                }

                var teslimatDto = new TeslimatDTO
                {
                    TeslimEdildiMi = viewModel.TeslimEdildiMi,
                    TeslimatTarihi = viewModel.TeslimatTarihi,
                    OlusturulmaTarihi = DateTime.Now,
                    Durum = viewModel.Durum,
                    IhaleKatilimId = viewModel.IhaleKatilimId,
                    SurucuId = viewModel.SurucuId
                };

                await _teslimatService.AddAsync(teslimatDto);
                TempData["SuccessMessage"] = "Teslimat başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await PopulateDropdownLists(viewModel);
                TempData["ErrorMessage"] = $"Hata oluştu: {ex.Message}. Inner: {ex.InnerException?.Message}";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var teslimatDto = await _teslimatService.GetByIdAsync(id);
            if (teslimatDto == null)
            {
                return NotFound();
            }

            var viewModel = new TeslimatViewModel
            {
                Id = teslimatDto.Id,
                TeslimEdildiMi = teslimatDto.TeslimEdildiMi,
                TeslimatTarihi = teslimatDto.TeslimatTarihi,
                OlusturulmaTarihi = teslimatDto.OlusturulmaTarihi,
                Durum = teslimatDto.Durum,
                IhaleKatilimId = teslimatDto.IhaleKatilimId,
                SurucuId = teslimatDto.SurucuId
            };

            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TeslimatViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownLists(viewModel);
                return View(viewModel);
            }

            var teslimatDto = new TeslimatDTO
            {
                Id = viewModel.Id,
                TeslimEdildiMi = viewModel.TeslimEdildiMi,
                TeslimatTarihi = viewModel.TeslimatTarihi,
                OlusturulmaTarihi = viewModel.OlusturulmaTarihi,
                Durum = viewModel.Durum,
                IhaleKatilimId = viewModel.IhaleKatilimId,
                SurucuId = viewModel.SurucuId
            };

            await _teslimatService.UpdateAsync(teslimatDto);
            TempData["SuccessMessage"] = "Teslimat başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var teslimatDto = await _teslimatService.GetByIdAsync(id);
            if (teslimatDto == null)
            {
                return NotFound();
            }

            var viewModel = new TeslimatViewModel
            {
                Id = teslimatDto.Id,
                TeslimEdildiMi = teslimatDto.TeslimEdildiMi,
                TeslimatTarihi = teslimatDto.TeslimatTarihi,
                OlusturulmaTarihi = teslimatDto.OlusturulmaTarihi,
                Durum = teslimatDto.Durum,
                IhaleKatilimId = teslimatDto.IhaleKatilimId,
                SurucuId = teslimatDto.SurucuId,
                EczaneAdi = teslimatDto.EczaneAdi,
                SurucuAdSoyad = teslimatDto.SurucuAdSoyad,
                DurumAdi = teslimatDto.Durum.ToString()
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teslimatDto = await _teslimatService.GetByIdAsync(id);
            if (teslimatDto != null)
            {
                await _teslimatService.DeleteAsync(teslimatDto);
                TempData["SuccessMessage"] = "Teslimat başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }

        private async Task PopulateDropdownLists(TeslimatViewModel viewModel)
        {
            // İhale Katılım listesi
            var ihaleKatilimlar = await _ihaleKatilimService.GetAllAsync();
            viewModel.IhaleKatilimlar = ihaleKatilimlar.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.IhaleId} - {x.EczaneAdi}"
            }).ToList();

            // Sürücü listesi
            var suruculer = await _surucuService.GetAllAsync();
            viewModel.Suruculer = suruculer.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.AdSoyad
            }).ToList();

            // Teslimat Durum listesi
            viewModel.Durumlar = Enum.GetValues<TeslimatDurum>()
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString()
                }).ToList();
        }
    }
} 