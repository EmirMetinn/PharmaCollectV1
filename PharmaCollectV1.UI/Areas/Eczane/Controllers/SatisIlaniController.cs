using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.UI.Models.ViewModels;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    public class SatisIlaniController : Controller
    {
        private readonly ISatisIlanService _satisIlanService;
        private readonly IUrunService _urunService;
        private readonly IEczaneService _eczaneService;

        public SatisIlaniController(ISatisIlanService satisIlanService, IUrunService urunService, IEczaneService eczaneService)
        {
            _satisIlanService = satisIlanService;
            _urunService = urunService;
            _eczaneService = eczaneService;
        }

        public async Task<IActionResult> Index()
        {
            int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
            
            try
            {
                var satisIlanlari = await _satisIlanService.GetByEczaneIdAsync(eczaneId);
                var model = satisIlanlari.Select(dto => new SatisIlaniViewModel
                {
                    Id = dto.Id,
                    UrunId = dto.UrunId,
                    UrunAdi = dto.UrunAdi,
                    MinimumMiktar = dto.Miktar,
                    Fiyat = dto.BirimFiyat,
                    Aciklama = dto.Aciklama,
                    KategoriAdi = dto.KategoriAdi,
                    MarkaAdi = dto.MarkaAdi,
                    YayinTarihi = dto.YayinAcilisTarihi,
                    AktifMi = dto.AktifMi
                }).ToList();

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanları yüklenirken bir hata oluştu.";
                return View(new List<SatisIlaniViewModel>());
            }
        }

        public async Task<IActionResult> Create()
        {
            var model = new SatisIlaniViewModel();
            await FillUrunDropdown(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SatisIlaniViewModel model)
        {
            ModelState.Remove("Urunler");
            ModelState.Remove("UrunAdi");
            
            if (!ModelState.IsValid)
            {
                await FillUrunDropdown(model);
                return View(model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var dto = new SatisIlanDTO
                {
                    UrunId = model.UrunId,
                    EczaneId = eczaneId,
                    Miktar = model.MinimumMiktar,
                    BirimFiyat = model.Fiyat,
                    Aciklama = model.Aciklama,
                    YayinAcilisTarihi = DateTime.Now,
                    SonKullanmaTarihi = DateTime.Now.AddMonths(6), // Varsayılan 6 ay
                    AktifMi = true
                };

                await _satisIlanService.AddAsync(dto);
                TempData["SuccessMessage"] = "Satış ilanı başarıyla oluşturuldu.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanı oluşturulurken bir hata oluştu.";
                await FillUrunDropdown(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dto = await _satisIlanService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Satış ilanı bulunamadı.";
                    return RedirectToAction("Index");
                }

                // Sadece kendi ilanlarını düzenleyebilir
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                if (dto.EczaneId != eczaneId)
                {
                    TempData["ErrorMessage"] = "Bu satış ilanını düzenleme yetkiniz yok.";
                    return RedirectToAction("Index");
                }

                var model = new SatisIlaniViewModel
                {
                    Id = dto.Id,
                    UrunId = dto.UrunId,
                    UrunAdi = dto.UrunAdi,
                    MinimumMiktar = dto.Miktar,
                    Fiyat = dto.BirimFiyat,
                    Aciklama = dto.Aciklama
                };

                await FillUrunDropdown(model);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanı yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SatisIlaniViewModel model)
        {
            ModelState.Remove("Urunler");
            ModelState.Remove("UrunAdi");
            
            if (!ModelState.IsValid)
            {
                await FillUrunDropdown(model);
                return View(model);
            }

            try
            {
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                
                var existingDto = await _satisIlanService.GetByIdAsync(model.Id);
                if (existingDto == null || existingDto.EczaneId != eczaneId)
                {
                    TempData["ErrorMessage"] = "Bu satış ilanını düzenleme yetkiniz yok.";
                    return RedirectToAction("Index");
                }

                var dto = new SatisIlanDTO
                {
                    Id = model.Id,
                    UrunId = model.UrunId,
                    EczaneId = eczaneId,
                    Miktar = model.MinimumMiktar,
                    BirimFiyat = model.Fiyat,
                    Aciklama = model.Aciklama,
                    YayinAcilisTarihi = existingDto.YayinAcilisTarihi, // Mevcut tarihi koru
                    SonKullanmaTarihi = existingDto.SonKullanmaTarihi, // Mevcut tarihi koru
                    AktifMi = existingDto.AktifMi // Mevcut durumu koru
                };

                await _satisIlanService.UpdateAsync(dto);
                TempData["SuccessMessage"] = "Satış ilanı başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanı güncellenirken bir hata oluştu.";
                await FillUrunDropdown(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dto = await _satisIlanService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Satış ilanı bulunamadı.";
                    return RedirectToAction("Index");
                }

                // Sadece kendi ilanlarını silebilir
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                if (dto.EczaneId != eczaneId)
                {
                    TempData["ErrorMessage"] = "Bu satış ilanını silme yetkiniz yok.";
                    return RedirectToAction("Index");
                }

                var model = new SatisIlaniViewModel
                {
                    Id = dto.Id,
                    UrunAdi = dto.UrunAdi,
                    MinimumMiktar = dto.Miktar,
                    Fiyat = dto.BirimFiyat,
                    Aciklama = dto.Aciklama,
                    YayinTarihi = dto.YayinAcilisTarihi
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanı yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var dto = await _satisIlanService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Satış ilanı bulunamadı.";
                    return RedirectToAction("Index");
                }

                // Sadece kendi ilanlarını silebilir
                int eczaneId = 1; // Giriş yapan eczane (dinamik olacak)
                if (dto.EczaneId != eczaneId)
                {
                    TempData["ErrorMessage"] = "Bu satış ilanını silme yetkiniz yok.";
                    return RedirectToAction("Index");
                }

                await _satisIlanService.DeleteAsync(dto);
                TempData["SuccessMessage"] = "Satış ilanı başarıyla silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Satış ilanı silinirken bir hata oluştu.";
            }

            return RedirectToAction("Index");
        }

        private async Task FillUrunDropdown(SatisIlaniViewModel model)
        {
            try
            {
                var urunler = await _urunService.GetAllAsync();
                model.Urunler = urunler.Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = $"{u.Ad} ({u.MarkaAdi})"
                }).ToList();
            }
            catch (Exception)
            {
                model.Urunler = new List<SelectListItem>();
            }
        }
    }
} 