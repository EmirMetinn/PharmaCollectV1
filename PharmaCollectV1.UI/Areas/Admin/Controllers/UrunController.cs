using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;
using AutoMapper;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UrunController : Controller
    {
        private readonly IUrunService _urunService;
        private readonly IMarkaService _markaService;
        private readonly IKategoriService _kategoriService;
        private readonly IMapper _mapper;

        public UrunController(IUrunService urunService, IMarkaService markaService, IKategoriService kategoriService, IMapper mapper)
        {
            _urunService = urunService;
            _markaService = markaService;
            _kategoriService = kategoriService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var urunDtos = await _urunService.GetAllAsync();
            var urunViewModels = urunDtos.Select(dto => new UrunViewModel
            {
                Id = dto.Id,
                Ad = dto.Ad,
                PiyasaFiyati = dto.PiyasaFiyati,
                UrunResim = dto.UrunResim,
                MarkaId = dto.MarkaId,
                KategoriId = dto.KategoriId,
                MarkaAdi = dto.MarkaAdi,
                KategoriAdi = dto.KategoriAdi
            }).ToList();

            return View(urunViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var urunDto = await _urunService.GetByIdAsync(id);
            if (urunDto == null)
            {
                return NotFound();
            }

            var urunViewModel = new UrunViewModel
            {
                Id = urunDto.Id,
                Ad = urunDto.Ad,
                PiyasaFiyati = urunDto.PiyasaFiyati,
                UrunResim = urunDto.UrunResim,
                MarkaId = urunDto.MarkaId,
                KategoriId = urunDto.KategoriId,
                MarkaAdi = urunDto.MarkaAdi,
                KategoriAdi = urunDto.KategoriAdi
            };

            return View(urunViewModel);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new UrunViewModel();
            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UrunViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Validation hatası: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    await PopulateDropdownLists(viewModel);
                    return View(viewModel);
                }

                var urunDto = new UrunDTO
                {
                    Ad = viewModel.Ad,
                    PiyasaFiyati = viewModel.PiyasaFiyati,
                    UrunResim = viewModel.UrunResim,
                    MarkaId = viewModel.MarkaId,
                    KategoriId = viewModel.KategoriId
                };

                await _urunService.AddAsync(urunDto);
                TempData["SuccessMessage"] = "Ürün başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hata oluştu: {ex.Message}. Inner: {ex.InnerException?.Message}";
                await PopulateDropdownLists(viewModel);
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var urunDto = await _urunService.GetByIdAsync(id);
            if (urunDto == null)
            {
                return NotFound();
            }

            var viewModel = new UrunViewModel
            {
                Id = urunDto.Id,
                Ad = urunDto.Ad,
                PiyasaFiyati = urunDto.PiyasaFiyati,
                UrunResim = urunDto.UrunResim,
                MarkaId = urunDto.MarkaId,
                KategoriId = urunDto.KategoriId
            };

            await PopulateDropdownLists(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UrunViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownLists(viewModel);
                return View(viewModel);
            }

            var urunDto = new UrunDTO
            {
                Id = viewModel.Id,
                Ad = viewModel.Ad,
                PiyasaFiyati = viewModel.PiyasaFiyati,
                UrunResim = viewModel.UrunResim,
                MarkaId = viewModel.MarkaId,
                KategoriId = viewModel.KategoriId
            };

            await _urunService.UpdateAsync(urunDto);
            TempData["SuccessMessage"] = "Ürün başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var urunDto = await _urunService.GetByIdAsync(id);
            if (urunDto == null)
            {
                return NotFound();
            }

            var viewModel = new UrunViewModel
            {
                Id = urunDto.Id,
                Ad = urunDto.Ad,
                PiyasaFiyati = urunDto.PiyasaFiyati,
                UrunResim = urunDto.UrunResim,
                MarkaId = urunDto.MarkaId,
                KategoriId = urunDto.KategoriId,
                MarkaAdi = urunDto.MarkaAdi,
                KategoriAdi = urunDto.KategoriAdi
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var urunDto = await _urunService.GetByIdAsync(id);
            if (urunDto != null)
            {
                await _urunService.DeleteAsync(urunDto);
                TempData["SuccessMessage"] = "Ürün başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }

        private async Task PopulateDropdownLists(UrunViewModel viewModel)
        {
            var markalar = await _markaService.GetAllAsync();
            var kategoriler = await _kategoriService.GetAllAsync();

            viewModel.Markalar = markalar.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = m.Ad
            }).ToList();

            viewModel.Kategoriler = kategoriler.Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.Ad
            }).ToList();
        }
    }
} 