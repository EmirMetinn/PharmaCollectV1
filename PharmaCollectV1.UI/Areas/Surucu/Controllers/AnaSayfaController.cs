using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using PharmaCollectV1.UI.Areas.Surucu.Views.Models;
using PharmaCollectV1.BL.DTOs;
using System.Linq;
using PharmaCollectV1.Core.Entities.Enums;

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
                var tamamlananTeslimatlar = teslimatlar.Where(t => t.Durum == TeslimatDurum.TeslimEdildi).ToList();
                
                // Sürücünün tüm ihalelerini getir (bekleyen + tamamlanan)
                var ihaleler = await _ihaleService.GetSurucununTumIhaleleriAsync(surucuId);
                
                // Debug için log
                System.Diagnostics.Debug.WriteLine($"=== ANA SAYFA DEBUG ===");
                System.Diagnostics.Debug.WriteLine($"Sürücü ID: {surucuId}");
                System.Diagnostics.Debug.WriteLine($"Toplam Teslimat: {teslimatlar?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Tamamlanan Teslimat: {tamamlananTeslimatlar?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Bulunan İhale Sayısı: {ihaleler?.Count ?? 0}");
                
                // Her ihale için bekleyen teslimat sayısını doldur
                foreach (var ihale in ihaleler)
                {
                    ihale.BekleyenTeslimatSayisi = 0;
                    if (teslimatlar != null)
                    {
                        var ihaleninTeslimatSayisi = teslimatlar.Count(t => t.IhaleId == ihale.Id);
                        var bekleyenSayisi = teslimatlar.Count(t => t.IhaleId == ihale.Id && t.Durum != TeslimatDurum.TeslimEdildi);
                        var tamamlananSayisi = teslimatlar.Count(t => t.IhaleId == ihale.Id && t.Durum == TeslimatDurum.TeslimEdildi);
                        
                        ihale.BekleyenTeslimatSayisi = bekleyenSayisi;
                        
                        System.Diagnostics.Debug.WriteLine($"İhale #{ihale.Id} ({ihale.UrunAdi}): Toplam={ihaleninTeslimatSayisi}, Bekleyen={bekleyenSayisi}, Tamamlanan={tamamlananSayisi}");
                    }
                }
                var viewModel = new SurucuPanelViewModel
                {
                    Surucu = surucu,
                    Teslimatlar = tamamlananTeslimatlar,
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

                // İstatistik verileri
                var teslimatlar = await _teslimatService.GetBySurucuIdAsync(surucuId);
                var tamamlananTeslimat = teslimatlar?.Count(t => t.Durum == TeslimatDurum.TeslimEdildi) ?? 0;
                var bekleyenTeslimat = teslimatlar?.Count(t => t.Durum != TeslimatDurum.TeslimEdildi) ?? 0;
                var toplamKm = tamamlananTeslimat * 25; // Ortalama 25 km varsayalım

                ViewBag.TamamlananTeslimat = tamamlananTeslimat;
                ViewBag.BekleyenTeslimat = bekleyenTeslimat;
                ViewBag.ToplamKm = toplamKm;
                
                return View(surucu);
            }
            catch (Exception ex)
            {
                ViewBag.HataMesaji = "Profil bilgileri yüklenirken bir hata oluştu.";
                ViewBag.TamamlananTeslimat = 0;
                ViewBag.BekleyenTeslimat = 0;
                ViewBag.ToplamKm = 0;
                return View(new SurucuDTO());
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProfilGuncelle(SurucuDTO surucuDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(surucuDto.Telefon))
                {
                    TempData["HataMesaji"] = "Telefon numarası boş olamaz!";
                    return RedirectToAction("Profil");
                }

                await _surucuService.UpdateAsync(surucuDto);
                TempData["BasariMesaji"] = "Profil bilgileriniz başarıyla güncellendi!";
                
                return RedirectToAction("Profil");
            }
            catch (Exception ex)
            {
                TempData["HataMesaji"] = "Profil güncellenirken bir hata oluştu.";
                return RedirectToAction("Profil");
            }
        }
    }
} 