using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KategoriController : Controller
    {
        private readonly IKategoriService _kategoriService;

        public KategoriController(IKategoriService kategoriService)
        {
            _kategoriService = kategoriService;
        }

        public async Task<IActionResult> Index()
        {
            var kategoriDtos = await _kategoriService.GetAllAsync();
            var kategoriViewModels = kategoriDtos.Select(dto => new KategoriViewModel
            {
                Id = dto.Id,
                Ad = dto.Ad
            }).ToList();

            return View(kategoriViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var kategoriDto = await _kategoriService.GetByIdAsync(id);
            if (kategoriDto == null)
            {
                return NotFound();
            }

            var viewModel = new KategoriViewModel
            {
                Id = kategoriDto.Id,
                Ad = kategoriDto.Ad
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new KategoriViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KategoriViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Validation hatası: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return View(viewModel);
                }

                var kategoriDto = new KategoriDTO
                {
                    Ad = viewModel.Ad
                };

                await _kategoriService.AddAsync(kategoriDto);
                TempData["SuccessMessage"] = "Kategori başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hata oluştu: {ex.Message}. Inner: {ex.InnerException?.Message}";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var kategoriDto = await _kategoriService.GetByIdAsync(id);
            if (kategoriDto == null)
            {
                return NotFound();
            }

            var viewModel = new KategoriViewModel
            {
                Id = kategoriDto.Id,
                Ad = kategoriDto.Ad
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(KategoriViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var kategoriDto = new KategoriDTO
            {
                Id = viewModel.Id,
                Ad = viewModel.Ad
            };

            await _kategoriService.UpdateAsync(kategoriDto);
            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var kategoriDto = await _kategoriService.GetByIdAsync(id);
            if (kategoriDto == null)
            {
                return NotFound();
            }

            var viewModel = new KategoriViewModel
            {
                Id = kategoriDto.Id,
                Ad = kategoriDto.Ad
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kategoriDto = await _kategoriService.GetByIdAsync(id);
            if (kategoriDto != null)
            {
                await _kategoriService.DeleteAsync(kategoriDto);
                TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }
    }
} 