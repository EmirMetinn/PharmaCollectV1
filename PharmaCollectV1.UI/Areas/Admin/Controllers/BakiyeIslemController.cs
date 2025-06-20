using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BakiyeIslemController : Controller
    {
        private readonly IBakiyeIslemService _bakiyeIslemService;

        public BakiyeIslemController(IBakiyeIslemService bakiyeIslemService)
        {
            _bakiyeIslemService = bakiyeIslemService;
        }

        public async Task<IActionResult> Index()
        {
            var bakiyeIslemDtos = await _bakiyeIslemService.GetAllAsync();
            var bakiyeIslemViewModels = bakiyeIslemDtos.Select(dto => new BakiyeIslemViewModel
            {
                Id = dto.Id,
                Tutar = dto.Tutar,
                Aciklama = dto.Aciklama,
                IslemTarihi = dto.IslemTarihi,
                OdemeGecmisiId = dto.OdemeGecmisiId,
                EczaneId = dto.EczaneId,
                IslemTuruId = dto.IslemTuruId,
                OdemeGecmisiAciklama = dto.OdemeSekli,
                EczaneAdi = dto.EczaneAdi,
                IslemTuruAdi = dto.IslemTuruAdi
            }).ToList();

            return View(bakiyeIslemViewModels);
        }
    }
} 