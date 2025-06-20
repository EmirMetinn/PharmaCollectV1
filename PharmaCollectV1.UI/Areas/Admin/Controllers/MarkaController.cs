using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MarkaController : Controller
    {
        private readonly IMarkaService _markaService;

        public MarkaController(IMarkaService markaService)
        {
            _markaService = markaService;
        }

        public async Task<IActionResult> Index()
        {
            var markaDtos = await _markaService.GetAllAsync();
            var markaViewModels = markaDtos.Select(dto => new MarkaViewModel
            {
                Id = dto.Id,
                Ad = dto.Ad
            }).ToList();

            return View(markaViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var markaDto = await _markaService.GetByIdAsync(id);
            if (markaDto == null)
            {
                return NotFound();
            }

            var viewModel = new MarkaViewModel
            {
                Id = markaDto.Id,
                Ad = markaDto.Ad
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new MarkaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MarkaViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Validation hatası: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return View(viewModel);
                }

                var markaDto = new MarkaDTO
                {
                    Ad = viewModel.Ad
                };

                await _markaService.AddAsync(markaDto);
                TempData["SuccessMessage"] = "Marka başarıyla eklendi.";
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
            var markaDto = await _markaService.GetByIdAsync(id);
            if (markaDto == null)
            {
                return NotFound();
            }

            var viewModel = new MarkaViewModel
            {
                Id = markaDto.Id,
                Ad = markaDto.Ad
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MarkaViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var markaDto = new MarkaDTO
            {
                Id = viewModel.Id,
                Ad = viewModel.Ad
            };

            await _markaService.UpdateAsync(markaDto);
            TempData["SuccessMessage"] = "Marka başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var markaDto = await _markaService.GetByIdAsync(id);
            if (markaDto == null)
            {
                return NotFound();
            }

            var viewModel = new MarkaViewModel
            {
                Id = markaDto.Id,
                Ad = markaDto.Ad
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var markaDto = await _markaService.GetByIdAsync(id);
            if (markaDto != null)
            {
                await _markaService.DeleteAsync(markaDto);
                TempData["SuccessMessage"] = "Marka başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }
    }
} 