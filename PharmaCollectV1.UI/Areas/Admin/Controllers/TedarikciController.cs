using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TedarikciController : Controller
    {
        private readonly ITedarikciService _tedarikciService;

        public TedarikciController(ITedarikciService tedarikciService)
        {
            _tedarikciService = tedarikciService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var tedarikciDtos = await _tedarikciService.GetAllAsync();
                var tedarikciViewModels = tedarikciDtos.Select(dto => new TedarikciViewModel
                {
                    Id = dto.Id,
                    Ad = dto.Ad,
                    Telefon = dto.Telefon,
                    Adres = dto.Adres,
                    EPosta = dto.EPosta,
                    IhaleSayisi = 0 // Bu hesaplanabilir, şimdilik 0
                }).ToList();

                return View(tedarikciViewModels);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçiler yüklenirken bir hata oluştu: {ex.Message}";
                return View(new List<TedarikciViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var tedarikciDto = await _tedarikciService.GetByIdAsync(id);
                if (tedarikciDto == null)
                {
                    TempData["ErrorMessage"] = "Tedarikçi bulunamadı.";
                    return RedirectToAction("Index");
                }

                var viewModel = new TedarikciViewModel
                {
                    Id = tedarikciDto.Id,
                    Ad = tedarikciDto.Ad,
                    Telefon = tedarikciDto.Telefon,
                    Adres = tedarikciDto.Adres,
                    EPosta = tedarikciDto.EPosta,
                    IhaleSayisi = 0 // Bu hesaplanabilir
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi detayları yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public IActionResult Create()
        {
            return View(new TedarikciViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TedarikciViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Lütfen tüm gerekli alanları doldurun.";
                    return View(viewModel);
                }

                var tedarikciDto = new TedarikciDTO
                {
                    Ad = viewModel.Ad,
                    Telefon = viewModel.Telefon,
                    Adres = viewModel.Adres,
                    EPosta = viewModel.EPosta
                };

                await _tedarikciService.AddAsync(tedarikciDto);
                TempData["SuccessMessage"] = "Tedarikçi başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi eklenirken bir hata oluştu: {ex.Message}";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var tedarikciDto = await _tedarikciService.GetByIdAsync(id);
                if (tedarikciDto == null)
                {
                    TempData["ErrorMessage"] = "Tedarikçi bulunamadı.";
                    return RedirectToAction("Index");
                }

                var viewModel = new TedarikciViewModel
                {
                    Id = tedarikciDto.Id,
                    Ad = tedarikciDto.Ad,
                    Telefon = tedarikciDto.Telefon,
                    Adres = tedarikciDto.Adres,
                    EPosta = tedarikciDto.EPosta
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi bilgileri yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TedarikciViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Lütfen tüm gerekli alanları doldurun.";
                    return View(viewModel);
                }

                var tedarikciDto = new TedarikciDTO
                {
                    Id = viewModel.Id,
                    Ad = viewModel.Ad,
                    Telefon = viewModel.Telefon,
                    Adres = viewModel.Adres,
                    EPosta = viewModel.EPosta
                };

                await _tedarikciService.UpdateAsync(tedarikciDto);
                TempData["SuccessMessage"] = "Tedarikçi başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi güncellenirken bir hata oluştu: {ex.Message}";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var tedarikciDto = await _tedarikciService.GetByIdAsync(id);
                if (tedarikciDto == null)
                {
                    TempData["ErrorMessage"] = "Tedarikçi bulunamadı.";
                    return RedirectToAction("Index");
                }

                var viewModel = new TedarikciViewModel
                {
                    Id = tedarikciDto.Id,
                    Ad = tedarikciDto.Ad,
                    Telefon = tedarikciDto.Telefon,
                    Adres = tedarikciDto.Adres,
                    EPosta = tedarikciDto.EPosta
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi detayları yüklenirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var tedarikciDto = await _tedarikciService.GetByIdAsync(id);
                if (tedarikciDto == null)
                {
                    TempData["ErrorMessage"] = "Tedarikçi bulunamadı.";
                    return RedirectToAction("Index");
                }

                await _tedarikciService.DeleteAsync(tedarikciDto);
                TempData["SuccessMessage"] = "Tedarikçi başarıyla silindi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tedarikçi silinirken bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
} 