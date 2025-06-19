using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using PharmaCollectV1.UI.Areas.Surucu.Views.Models;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Areas.Surucu.Controllers
{
    [Area("Surucu")]
    public class AnaSayfaController : Controller
    {
        private readonly IIhaleService _ihaleService;
        private readonly ITeslimatService _teslimatService;
        private readonly ISurucuService _surucuService;

        public AnaSayfaController(
            IIhaleService ihaleService, 
            ITeslimatService teslimatService,
            ISurucuService surucuService)
        {
            _ihaleService = ihaleService;
            _teslimatService = teslimatService;
            _surucuService = surucuService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var surucuId = 1;
                var surucu = await _surucuService.GetByIdAsync(surucuId);
                var teslimatlar = await _teslimatService.GetBySurucuIdAsync(surucuId);
                var ihaleler = await _ihaleService.GetSurucuyeAtanmisIhaleleriAsync(surucuId);
                var viewModel = new SurucuPanelViewModel
                {
                    Surucu = surucu,
                    Teslimatlar = teslimatlar,
                    Ihaleler = ihaleler
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Hata durumunda boş model gönder
                return View(new SurucuPanelViewModel
                {
                    Surucu = null,
                    Teslimatlar = new List<TeslimatDTO>(),
                    Ihaleler = new List<IhaleDTO>()
                });
            }
        }

        public async Task<IActionResult> Profil()
        {
            try
            {
                var surucuId = 1; // Geçici olarak ID=1
                var surucu = await _surucuService.GetByIdAsync(surucuId);
                
                if (surucu == null)
                {
                    ViewBag.HataMesaji = "Sürücü bilgileri bulunamadı.";
                    return View(new SurucuDTO());
                }
                
                return View(surucu);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Profil bilgileri yüklenirken bir hata oluştu.";
                return View(new SurucuDTO());
            }
        }
    }
} 