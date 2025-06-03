using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SatisIlanController : Controller
    {
        private readonly ISatisIlanService _satisIlanService;
        private readonly IUrunService _urunService;
        private readonly IEczaneService _eczaneService;

        public SatisIlanController(ISatisIlanService satisIlanService, IUrunService urunService, IEczaneService eczaneService)
        {
            _satisIlanService = satisIlanService;
            _urunService = urunService;
            _eczaneService = eczaneService;
        }

        public async Task<IActionResult> Index()
        {
            var satisIlanDtos = await _satisIlanService.GetAllAsync();
            var satisIlanViewModels = satisIlanDtos.Select(dto => new SatisIlanViewModel
            {
                Id = dto.Id,
                BirimFiyat = dto.BirimFiyat,
                Miktar = dto.Miktar,
                SonKullanmaTarihi = dto.SonKullanmaTarihi,
                YayinAcilisTarihi = dto.YayinAcilisTarihi,
                UrunId = dto.UrunId,
                EczaneId = dto.EczaneId,
                UrunAdi = dto.UrunAdi,
                EczaneAdi = dto.EczaneAdi,
                KategoriAdi = dto.KategoriAdi,
                MarkaAdi = dto.MarkaAdi
            }).ToList();

            return View(satisIlanViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var satisIlanDto = await _satisIlanService.GetByIdAsync(id);
            if (satisIlanDto == null)
            {
                return NotFound();
            }

            var viewModel = new SatisIlanViewModel
            {
                Id = satisIlanDto.Id,
                BirimFiyat = satisIlanDto.BirimFiyat,
                Miktar = satisIlanDto.Miktar,
                SonKullanmaTarihi = satisIlanDto.SonKullanmaTarihi,
                YayinAcilisTarihi = satisIlanDto.YayinAcilisTarihi,
                UrunId = satisIlanDto.UrunId,
                EczaneId = satisIlanDto.EczaneId,
                UrunAdi = satisIlanDto.UrunAdi,
                EczaneAdi = satisIlanDto.EczaneAdi,
                KategoriAdi = satisIlanDto.KategoriAdi,
                MarkaAdi = satisIlanDto.MarkaAdi
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new SatisIlanViewModel();
            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SatisIlanViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownLists(viewModel);
                return View(viewModel);
            }

            var satisIlanDto = new SatisIlanDTO
            {
                BirimFiyat = viewModel.BirimFiyat,
                Miktar = viewModel.Miktar,
                SonKullanmaTarihi = viewModel.SonKullanmaTarihi,
                YayinAcilisTarihi = viewModel.YayinAcilisTarihi,
                UrunId = viewModel.UrunId,
                EczaneId = viewModel.EczaneId,
                AktifMi = true
            };

            await _satisIlanService.AddAsync(satisIlanDto);
            TempData["SuccessMessage"] = "Satış ilanı başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var satisIlanDto = await _satisIlanService.GetByIdAsync(id);
            if (satisIlanDto == null)
            {
                return NotFound();
            }

            var viewModel = new SatisIlanViewModel
            {
                Id = satisIlanDto.Id,
                BirimFiyat = satisIlanDto.BirimFiyat,
                Miktar = satisIlanDto.Miktar,
                SonKullanmaTarihi = satisIlanDto.SonKullanmaTarihi,
                YayinAcilisTarihi = satisIlanDto.YayinAcilisTarihi,
                UrunId = satisIlanDto.UrunId,
                EczaneId = satisIlanDto.EczaneId
            };

            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SatisIlanViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownLists(viewModel);
                return View(viewModel);
            }

            var satisIlanDto = new SatisIlanDTO
            {
                Id = viewModel.Id,
                BirimFiyat = viewModel.BirimFiyat,
                Miktar = viewModel.Miktar,
                SonKullanmaTarihi = viewModel.SonKullanmaTarihi,
                YayinAcilisTarihi = viewModel.YayinAcilisTarihi,
                UrunId = viewModel.UrunId,
                EczaneId = viewModel.EczaneId,
                AktifMi = true
            };

            await _satisIlanService.UpdateAsync(satisIlanDto);
            TempData["SuccessMessage"] = "Satış ilanı başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var satisIlanDto = await _satisIlanService.GetByIdAsync(id);
            if (satisIlanDto == null)
            {
                return NotFound();
            }

            var viewModel = new SatisIlanViewModel
            {
                Id = satisIlanDto.Id,
                BirimFiyat = satisIlanDto.BirimFiyat,
                Miktar = satisIlanDto.Miktar,
                SonKullanmaTarihi = satisIlanDto.SonKullanmaTarihi,
                YayinAcilisTarihi = satisIlanDto.YayinAcilisTarihi,
                UrunId = satisIlanDto.UrunId,
                EczaneId = satisIlanDto.EczaneId,
                UrunAdi = satisIlanDto.UrunAdi,
                EczaneAdi = satisIlanDto.EczaneAdi,
                KategoriAdi = satisIlanDto.KategoriAdi,
                MarkaAdi = satisIlanDto.MarkaAdi
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var satisIlanDto = await _satisIlanService.GetByIdAsync(id);
            if (satisIlanDto != null)
            {
                await _satisIlanService.DeleteAsync(satisIlanDto);
                TempData["SuccessMessage"] = "Satış ilanı başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }

        private async Task PopulateDropdownLists(SatisIlanViewModel viewModel)
        {
            var urunler = await _urunService.GetAllAsync();
            var eczaneler = await _eczaneService.GetAllAsync();

            viewModel.Urunler = urunler.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = u.Ad
            }).ToList();

            viewModel.Eczaneler = eczaneler.Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.EczaneAdi
            }).ToList();
        }
    }
} 