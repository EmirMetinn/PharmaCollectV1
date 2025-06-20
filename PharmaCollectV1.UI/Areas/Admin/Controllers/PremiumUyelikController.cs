using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PremiumUyelikController : Controller
    {
        private readonly IPremiumUyelikService _premiumUyelikService;

        public PremiumUyelikController(IPremiumUyelikService premiumUyelikService)
        {
            _premiumUyelikService = premiumUyelikService;
        }

        public async Task<IActionResult> Index()
        {
            var premiumUyelikDtos = await _premiumUyelikService.GetAllAsync();
            var premiumUyelikViewModels = premiumUyelikDtos.Select(dto => new PremiumUyelikViewModel
            {
                Id = dto.Id,
                BaslangicTarihi = dto.BaslangicTarihi,
                BitisTarihi = dto.BitisTarihi,
                AktifMi = dto.AktifMi,
                EczaneId = dto.EczaneId,
                Eczane = new EczaneViewModel { Id = dto.EczaneId, EczaneAdi = dto.EczaneAdi }
            }).ToList();

            return View(premiumUyelikViewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var premiumUyelikDto = await _premiumUyelikService.GetByIdAsync(id);
            if (premiumUyelikDto == null)
            {
                return NotFound();
            }

            var viewModel = new PremiumUyelikViewModel
            {
                Id = premiumUyelikDto.Id,
                BaslangicTarihi = premiumUyelikDto.BaslangicTarihi,
                BitisTarihi = premiumUyelikDto.BitisTarihi,
                AktifMi = premiumUyelikDto.AktifMi,
                EczaneId = premiumUyelikDto.EczaneId,
                Eczane = new EczaneViewModel { Id = premiumUyelikDto.EczaneId, EczaneAdi = premiumUyelikDto.EczaneAdi }
            };

            return View(viewModel);
        }
    }
} 