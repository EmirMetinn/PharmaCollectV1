using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class IslemTuruController : Controller
    {
        private readonly IIslemTuruService _islemTuruService;

        public IslemTuruController(IIslemTuruService islemTuruService)
        {
            _islemTuruService = islemTuruService;
        }

        public async Task<IActionResult> Index()
        {
            var islemTuruDtos = await _islemTuruService.GetAllAsync();
            var islemTuruViewModels = islemTuruDtos.Select(dto => new IslemTuruViewModel
            {
                Id = dto.Id,
                IslemAdi = dto.IslemAdi
            }).ToList();

            return View(islemTuruViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var islemTuruDto = await _islemTuruService.GetByIdAsync(id);
            if (islemTuruDto == null)
            {
                return NotFound();
            }

            var viewModel = new IslemTuruViewModel
            {
                Id = islemTuruDto.Id,
                IslemAdi = islemTuruDto.IslemAdi
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new IslemTuruViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IslemTuruViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Validation hatası: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return View(viewModel);
                }

                var islemTuruDto = new IslemTuruDTO
                {
                    IslemAdi = viewModel.IslemAdi
                };

                await _islemTuruService.AddAsync(islemTuruDto);
                TempData["SuccessMessage"] = "İşlem türü başarıyla eklendi.";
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
            var islemTuruDto = await _islemTuruService.GetByIdAsync(id);
            if (islemTuruDto == null)
            {
                return NotFound();
            }

            var viewModel = new IslemTuruViewModel
            {
                Id = islemTuruDto.Id,
                IslemAdi = islemTuruDto.IslemAdi
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IslemTuruViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var islemTuruDto = new IslemTuruDTO
            {
                Id = viewModel.Id,
                IslemAdi = viewModel.IslemAdi
            };

            await _islemTuruService.UpdateAsync(islemTuruDto);
            TempData["SuccessMessage"] = "İşlem türü başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var islemTuruDto = await _islemTuruService.GetByIdAsync(id);
            if (islemTuruDto == null)
            {
                return NotFound();
            }

            var viewModel = new IslemTuruViewModel
            {
                Id = islemTuruDto.Id,
                IslemAdi = islemTuruDto.IslemAdi
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var islemTuruDto = await _islemTuruService.GetByIdAsync(id);
            if (islemTuruDto != null)
            {
                await _islemTuruService.DeleteAsync(islemTuruDto);
                TempData["SuccessMessage"] = "İşlem türü başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }
    }
} 