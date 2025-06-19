using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.UI.Models.ViewModels;
using PharmaCollectV1.Core.Entities.Concrete;
using System;

namespace PharmaCollectV1.UI.Areas.Eczane.Controllers
{
    [Area("Eczane")]
    [Authorize(Roles = "Eczane,Admin")]
    public class EczaneController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly IIlceService _ilceService;
        private readonly IIhaleService _ihaleService;
        private readonly IIhaleKatilimService _ihaleKatilimService;



        public EczaneController(IEczaneService eczaneService, IIlceService ilceService, IIhaleService ihaleService, IIhaleKatilimService ıhaleKatilimService)
        {
            _eczaneService = eczaneService;
            _ilceService = ilceService;
            _ihaleService = ihaleService;
            _ihaleKatilimService = ıhaleKatilimService;
        }


        private async Task FillDropdowns(EczaneViewModel model)
        {
            var ilceler = await _ilceService.GetAllAsync();
            model.Ilceler = ilceler.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Ad }).ToList();
        }

        public async Task<IActionResult> Index(string? arama, int? ilceId)
        {
            // Tüm eczaneleri getir
            var dtos = await _eczaneService.GetAllAsync();
            
            // Filtreleme uygula
            var filtrelenmisEczaneler = dtos.AsQueryable();
            
            // Arama filtresi (Eczane adı veya sahip adı)
            if (!string.IsNullOrEmpty(arama))
            {
                filtrelenmisEczaneler = filtrelenmisEczaneler.Where(x => 
                    x.EczaneAdi.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                    x.SahipAdSoyad.Contains(arama, StringComparison.OrdinalIgnoreCase));
            }
            
            // İlçe filtresi
            if (ilceId.HasValue && ilceId.Value > 0)
            {
                filtrelenmisEczaneler = filtrelenmisEczaneler.Where(x => x.IlceId == ilceId.Value);
            }
            
            // ViewModel'e dönüştür (İlçe adları ile birlikte)
            var tumIlceler = await _ilceService.GetAllAsync();
            
            // Query'yi materialize et - IQueryable'dan IEnumerable'a çevir
            var eczaneList = filtrelenmisEczaneler.ToList();
            
            var models = eczaneList.Select(dto =>
            {
                // Artık memory'de çalışıyoruz - block body kullanılabilir
                var ilce = tumIlceler.FirstOrDefault(i => i.Id == dto.IlceId);
                return new EczaneViewModel
                {
                    Id = dto.Id,
                    EczaneAdi = dto.EczaneAdi,
                    SahipAdSoyad = dto.SahipAdSoyad,
                    Adres = dto.Adres,
                    Telefon = dto.Telefon,
                    TicketAdet = dto.TicketAdet,
                    Bakiye = dto.Bakiye,
                    IlceId = dto.IlceId,
                    IlceAdi = ilce?.Ad ?? "Bilinmiyor"  // Artık ?. kullanabilirz
                };
            }).ToList();

            // İlçe dropdown için ViewBag
            ViewBag.Ilceler = tumIlceler.Select(i => new SelectListItem 
            { 
                Value = i.Id.ToString(), 
                Text = i.Ad,
                Selected = i.Id == (ilceId ?? 0)
            }).ToList();
            
            // Arama değerlerini View'a gönder
            ViewBag.AramaMetni = arama;
            ViewBag.SeciliIlceId = ilceId;
            ViewBag.ToplamSonuc = models.Count;
            ViewBag.ToplamEczane = dtos.Count();

            return View(models);
        }

        public async Task<IActionResult> Create()
        {
            var ilceler =
            ViewBag.Ilceler = await _ilceService.GetAllAsync();
            var model = new EczaneViewModel();
            await FillDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EczaneViewModel model)
        {
            ModelState.Remove("Ilceler");
            if (!ModelState.IsValid)
            {
                await FillDropdowns(model);
                return View(model);
            }

            var dto = new EczaneDTO
            {
                EczaneAdi = model.EczaneAdi,
                SahipAdSoyad = model.SahipAdSoyad,
                Adres = model.Adres,
                Telefon = model.Telefon,
                TicketAdet = model.TicketAdet,
                Bakiye = model.Bakiye,
                IlceId = model.IlceId,
                KullaniciId = 1 // Sabit kullanıcı ID
            };

            await _eczaneService.AddAsync(dto);
            TempData["SuccessMessage"] = "Eczane başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                SahipAdSoyad = dto.SahipAdSoyad,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                TicketAdet = dto.TicketAdet,
                Bakiye = dto.Bakiye,
                IlceId = dto.IlceId,
            };

            await FillDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EczaneViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillDropdowns(model);
                return View(model);
            }

            var dto = new EczaneDTO
            {
                Id = model.Id,
                EczaneAdi = model.EczaneAdi,
                SahipAdSoyad = model.SahipAdSoyad,
                Adres = model.Adres,
                Telefon = model.Telefon,
                TicketAdet = model.TicketAdet,
                Bakiye = model.Bakiye,
                IlceId = model.IlceId,
                KullaniciId = 1 // Sabit kullanıcı ID
            };

            await _eczaneService.UpdateAsync(dto);
            TempData["SuccessMessage"] = "Eczane başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detail(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            // İlçe adını al
            var ilce = await _ilceService.GetByIdAsync(dto.IlceId);

            var model = new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                SahipAdSoyad = dto.SahipAdSoyad,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                TicketAdet = dto.TicketAdet,
                Bakiye = dto.Bakiye,
                IlceId = dto.IlceId,
                IlceAdi = ilce?.Ad ?? "Bilinmiyor"
            };

            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _eczaneService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = new EczaneViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var dto = await _eczaneService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return RedirectToAction("Index");
                }

                await _eczaneService.DeleteAsync(dto);
                TempData["SuccessMessage"] = "Eczane başarıyla silindi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Eczane silinirken hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Profile(int? id)
        {
            // Eğer id verilmemişse, default olarak 1 kullan (login sistemi geldiğinde session'dan alınacak)
            int eczaneId = id ?? 1;
            
            var dto = await _eczaneService.GetByIdAsync(eczaneId);
            if (dto == null) 
            {
                TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                return RedirectToAction("Index");
            }

            // İlçe adını al
            var ilce = await _ilceService.GetByIdAsync(dto.IlceId);

            var model = new ProfileViewModel
            {
                Id = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                SahipAdSoyad = dto.SahipAdSoyad,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                TicketAdet = dto.TicketAdet,
                Bakiye = dto.Bakiye,
                IlceAdi = ilce?.Ad ?? "Bilinmiyor",
                UyelikTarihi = DateTime.Now.AddMonths(-6), // Demo data
                SonGiris = DateTime.Now.AddHours(-2), // Demo data
                PremiumAktifMi = dto.Bakiye > 1000, // Demo logic
                PremiumBaslangic = dto.Bakiye > 1000 ? DateTime.Now.AddMonths(-1) : null,
                PremiumBitis = dto.Bakiye > 1000 ? DateTime.Now.AddMonths(1) : null
            };

            return View(model);
        }

        // Bakiye Yükleme İşlemleri
        public async Task<IActionResult> BakiyeYukle()
        {
            // HttpContext'ten kullanıcı ID'si alınacak (şimdilik mock)
            int eczaneId = GetCurrentEczaneId();
            
            var dto = await _eczaneService.GetByIdAsync(eczaneId);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                return RedirectToAction("Profile");
            }

            var model = new BakiyeYukleViewModel
            {
                EczaneId = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                MevcutBakiye = dto.Bakiye,
                Miktar = 0
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BakiyeYukle(BakiyeYukleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Model state invalid ise, mevcut bakiyeyi tekrar yükle
                var currentDto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (currentDto != null)
                {
                    model.MevcutBakiye = currentDto.Bakiye;
                    model.EczaneAdi = currentDto.EczaneAdi;
                }
                return View(model);
            }

            try
            {
                // Eczane bilgilerini al
                var dto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                    return RedirectToAction("Profile");
                }

                // Bakiyeyi güncelle
                dto.Bakiye += model.Miktar;
                await _eczaneService.UpdateAsync(dto);

                // Başarı mesajı
                TempData["SuccessMessage"] = $"Bakiyenize {model.Miktar:C2} başarıyla yüklendi. Yeni bakiyeniz: {dto.Bakiye:C2}";
                
                // TODO: Burada ödeme işlemi loglanabilir
                // await _odemeGecmisiService.AddAsync(new OdemeGecmisiDTO { ... });

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bakiye yükleme işlemi başarısız: {ex.Message}";
                
                // Model'i tekrar doldur
                var currentDto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (currentDto != null)
                {
                    model.MevcutBakiye = currentDto.Bakiye;
                    model.EczaneAdi = currentDto.EczaneAdi;
                }
                
                return View(model);
            }
        }

        // Ticket Satın Alma İşlemleri
        public async Task<IActionResult> TicketSatinAl()
        {
            // HttpContext'ten kullanıcı ID'si alınacak (şimdilik mock)
            int eczaneId = GetCurrentEczaneId();
            
            var dto = await _eczaneService.GetByIdAsync(eczaneId);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                return RedirectToAction("Profile");
            }

            var model = new TicketSatinAlViewModel
            {
                EczaneId = dto.Id,
                EczaneAdi = dto.EczaneAdi,
                MevcutBakiye = dto.Bakiye,
                MevcutTicketSayisi = dto.TicketAdet,
                TicketSayisi = 1 // Varsayılan olarak 1 ticket
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TicketSatinAl(TicketSatinAlViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Model state invalid ise, mevcut bilgileri tekrar yükle
                var currentDto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (currentDto != null)
                {
                    model.MevcutBakiye = currentDto.Bakiye;
                    model.MevcutTicketSayisi = currentDto.TicketAdet;
                    model.EczaneAdi = currentDto.EczaneAdi;
                }
                return View(model);
            }

            try
            {
                // Eczane bilgilerini al
                var dto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                    return RedirectToAction("Profile");
                }

                // Toplam tutarı hesapla
                decimal toplamTutar = model.TicketSayisi * model.TicketFiyati;

                // Bakiye kontrolü
                if (dto.Bakiye < toplamTutar)
                {
                    TempData["ErrorMessage"] = $"Yetersiz bakiye! Gerekli tutar: {toplamTutar:C2}, Mevcut bakiye: {dto.Bakiye:C2}. " +
                                             $"Eksik tutar: {(toplamTutar - dto.Bakiye):C2}";
                    
                    // Model'i tekrar doldur
                    model.MevcutBakiye = dto.Bakiye;
                    model.MevcutTicketSayisi = dto.TicketAdet;
                    model.EczaneAdi = dto.EczaneAdi;
                    
                    return View(model);
                }

                // Bakiyeyi düş ve ticket sayısını artır
                dto.Bakiye -= toplamTutar;
                dto.TicketAdet += model.TicketSayisi;
                
                await _eczaneService.UpdateAsync(dto);

                // Başarı mesajı
                TempData["SuccessMessage"] = $"{model.TicketSayisi} adet ticket başarıyla satın alındı! " +
                                           $"Ödenen tutar: {toplamTutar:C2}. " +
                                           $"Yeni bakiyeniz: {dto.Bakiye:C2}, " +
                                           $"Toplam ticket sayınız: {dto.TicketAdet}";
                
                // TODO: Burada ticket satın alma işlemi loglanabilir
                // await _ticketSatinAlmaGecmisiService.AddAsync(new TicketSatinAlmaDTO { ... });

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ticket satın alma işlemi başarısız: {ex.Message}";
                
                // Model'i tekrar doldur
                var currentDto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (currentDto != null)
                {
                    model.MevcutBakiye = currentDto.Bakiye;
                    model.MevcutTicketSayisi = currentDto.TicketAdet;
                    model.EczaneAdi = currentDto.EczaneAdi;
                }
                
                return View(model);
            }
        }

        // Premium Üyelik İşlemleri
        public async Task<IActionResult> PremiumOl()
        {
            try
            {
                // Session'dan eczane ID'si al (yoksa varsayılan olarak 1 kullan)
                int eczaneId = GetCurrentEczaneId();
                
                var dto = await _eczaneService.GetByIdAsync(eczaneId);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                    return RedirectToAction("Profile");
                }

                // Zaten premium üye mi kontrol et
                if (dto.UyelikTipi == "Premium" && dto.PremiumBitis.HasValue && dto.PremiumBitis.Value > DateTime.Now)
                {
                    TempData["InfoMessage"] = "Zaten Premium üyesiniz!";
                    return RedirectToAction("Profile");
                }

                var model = new PremiumOlViewModel
                {
                    EczaneId = dto.Id,
                    EczaneAdi = dto.EczaneAdi,
                    MevcutBakiye = dto.Bakiye,
                    MevcutUyelikTipi = dto.UyelikTipi ?? "Standart",
                    PremiumAktifMi = dto.UyelikTipi == "Premium" && dto.PremiumBitis.HasValue && dto.PremiumBitis.Value > DateTime.Now,
                    PremiumBaslangic = dto.PremiumBaslangic,
                    PremiumBitis = dto.PremiumBitis,
                    SecilenPaketSure = 365 // Varsayılan olarak 1 yıl
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Premium üyelik sayfası yüklenirken hata oluştu: {ex.Message}";
                return RedirectToAction("Profile");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PremiumOl(PremiumOlViewModel model)
        {
            try
            {
                // Model doğrulama
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Lütfen tüm gerekli alanları doldurun.";
                    return View(model);
                }

                // Eczane bilgilerini al - Fresh data from DB
                var dto = await _eczaneService.GetByIdAsync(model.EczaneId);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Eczane bilgisi bulunamadı.";
                    return RedirectToAction("Profile");
                }

                // Zaten premium üye mi kontrol et
                if (dto.UyelikTipi == "Premium" && dto.PremiumBitis.HasValue && dto.PremiumBitis.Value > DateTime.Now)
                {
                    TempData["InfoMessage"] = "Zaten Premium üyesiniz!";
                    return RedirectToAction("Profile");
                }

                // Seçilen pakete göre fiyatı hesapla
                decimal premiumFiyati = model.SecilenPaketFiyati;

                // Bakiye kontrolü
                if (dto.Bakiye < premiumFiyati)
                {
                    TempData["ErrorMessage"] = $"Yetersiz bakiye! Premium üyelik için gerekli tutar: {premiumFiyati:C2}, " +
                                             $"Mevcut bakiye: {dto.Bakiye:C2}. " +
                                             $"Eksik tutar: {(premiumFiyati - dto.Bakiye):C2}";
                    
                    // Model'i güncel verilerle doldur
                    model.MevcutBakiye = dto.Bakiye;
                    model.EczaneAdi = dto.EczaneAdi;
                    model.MevcutUyelikTipi = dto.UyelikTipi ?? "Standart";
                    
                    return View(model);
                }

                // Premium üyelik işlemini gerçekleştir
                dto.Bakiye -= premiumFiyati;
                dto.UyelikTipi = "Premium";
                dto.PremiumBaslangic = DateTime.Now;
                dto.PremiumBitis = DateTime.Now.AddDays(model.SecilenPaketSure);
                
                // Güncelleme işlemi
                await _eczaneService.UpdateAsync(dto);

                // Başarı mesajı
                string paketAdi = GetPaketAdi(model.SecilenPaketSure);
                TempData["SuccessMessage"] = $"Tebrikler! {paketAdi} Premium üyeliğiniz başarıyla aktif edildi! " +
                                           $"Ödenen tutar: {premiumFiyati:C2}. " +
                                           $"Premium üyeliğiniz {dto.PremiumBitis:dd.MM.yyyy} tarihine kadar geçerlidir. " +
                                           $"Yeni bakiyeniz: {dto.Bakiye:C2}";
                
                // Session'ı güncelle (varsa)
                HttpContext.Session.SetString("EczaneUyelikTipi", "Premium");
                
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Premium üyelik işlemi başarısız: {ex.Message}";
                
                // Model'i güncel verilerle doldur
                try
                {
                    var currentDto = await _eczaneService.GetByIdAsync(model.EczaneId);
                    if (currentDto != null)
                    {
                        model.MevcutBakiye = currentDto.Bakiye;
                        model.EczaneAdi = currentDto.EczaneAdi;
                        model.MevcutUyelikTipi = currentDto.UyelikTipi ?? "Standart";
                    }
                }
                catch
                {
                    // Eğer bu da başarısız olursa, en azından hata mesajını göster
                }
                
                return View(model);
            }
        }

        // Helper method: Paket adını getir
        private string GetPaketAdi(int gunSayisi)
        {
            return gunSayisi switch
            {
                30 => "1 Aylık",
                90 => "3 Aylık",
                180 => "6 Aylık",
                365 => "1 Yıllık",
                _ => $"{gunSayisi} Günlük"
            };
        }

        // Helper method: Kullanıcı ID'sini al (Claims'den)
        private int GetCurrentEczaneId()
        {
            // Claims'den eczane ID'si almaya çalış
            var eczaneIdClaim = HttpContext.User.FindFirst("EczaneId")?.Value;
            if (!string.IsNullOrEmpty(eczaneIdClaim) && int.TryParse(eczaneIdClaim, out int eczaneId))
            {
                return eczaneId;
            }
            
            // Fallback: Session'dan eczane ID'si almaya çalış
            var sessionEczaneId = HttpContext.Session.GetString("EczaneId");
            if (!string.IsNullOrEmpty(sessionEczaneId) && int.TryParse(sessionEczaneId, out int sessionId))
            {
                return sessionId;
            }
            
            return 1; // Şimdilik varsayılan değer
        }

        // Helper method: Session'a eczane ID'si kaydet
        private void SetCurrentEczaneId(int eczaneId)
        {
            HttpContext.Session.SetString("EczaneId", eczaneId.ToString());
        }

        public async Task<IActionResult> KatilabilecegiIhaleler()
        {
            int eczaneId = GetCurrentEczaneId();
            var eczane = await _eczaneService.GetByIdAsync(eczaneId);

            var ihaleler = await _ihaleService.GetAllAsync();
            var uygunIhaleler = ihaleler
                .Where(x => x.IlceIdList.Contains(eczane.IlceId))
                .ToList();

            return View(uygunIhaleler);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IhaleyeKatil(int ihaleId, int talepMiktar)
        {
            int eczaneId = 1; // Login sonrası dinamik olacak
            var eczane = await _eczaneService.GetByIdAsync(eczaneId);

            if (eczane.TicketAdet < 1)
            {
                TempData["ErrorMessage"] = "İhaleye katılmak için yeterli ticket'ınız yok.";
                return RedirectToAction("KatilabilecegiIhaleler");
            }

            // Talep miktarı kontrolü
            if (talepMiktar <= 0)
            {
                TempData["ErrorMessage"] = "Talep miktarı 0'dan büyük olmalıdır.";
                return RedirectToAction("KatilabilecegiIhaleler");
            }

            try
            {
                await _ihaleKatilimService.IhaleyeKatilAsync(eczaneId, ihaleId, talepMiktar);

                // Ticket 1 azaltılır
                eczane.TicketAdet -= 1;
                await _eczaneService.UpdateAsync(eczane);

                TempData["SuccessMessage"] = $"İhaleye {talepMiktar} adet talep ile başarıyla katıldınız. 1 ticket eksildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hata oluştu: {ex.Message}";
            }

            return RedirectToAction("KatilabilecegiIhaleler");
        }
        public async Task<IActionResult> KatildigiIhaleler()
        {
            int eczaneId = 1; // Giriş yapan eczane
            var katilimlar = await _ihaleKatilimService.GetByEczaneIdAsync(eczaneId);
            var ihaleler = await _ihaleService.GetAllAsync();
            var model = katilimlar.Select(katilim =>
            {
                var ihale = ihaleler.FirstOrDefault(i => i.Id == katilim.IhaleId);

                // Kar oranı hesaplama (Piyasa fiyatı - İhale fiyatı) / İhale fiyatı * 100
                decimal? karOrani = null;
                if (ihale != null && ihale.UrunIhaleFiyati > 0)
                {
                    karOrani = ((ihale.PiyasaFiyati - ihale.UrunIhaleFiyati) / ihale.UrunIhaleFiyati) * 100;
                }

                // İhale sonucu belirleme
                string ihaleSonucu = "Beklemede";
                if (ihale != null)
                {
                    if (DateTime.Now > ihale.BitisTarihi)
                    {
                        // İhale bitti, sonuç belirlenir (şimdilik rastgele, gerçekte iş mantığına göre)
                        // Bu kısım iş mantığına göre düzenlenebilir
                        var random = new Random(katilim.Id); // Sabit sonuç için seed kullanıyoruz
                        ihaleSonucu = random.Next(0, 2) == 0 ? "Kazandı" : "Kaybetti";
                    }
                    else if (DateTime.Now >= ihale.BaslangicTarihi)
                    {
                        ihaleSonucu = "Devam Ediyor";
                    }
                    else
                    {
                        ihaleSonucu = "Başlamadı";
                    }
                }

                return new KatildigiIhaleViewModel
                {
                    IhaleId = katilim.IhaleId,
                    UrunAdi = ihale?.UrunAdi,
                    TedarikciAdi = ihale?.TedarikciAdi,
                    HedefMiktar = ihale?.HedefMiktar ?? 0,
                    PiyasaFiyati = ihale?.PiyasaFiyati ?? 0,
                    UrunIhaleFiyati = ihale?.UrunIhaleFiyati ?? 0,
                    BaslangicTarihi = ihale?.BaslangicTarihi ?? DateTime.MinValue,
                    BitisTarihi = ihale?.BitisTarihi ?? DateTime.MinValue,
                    KatilimTarihi = DateTime.Now, // veya katilimda varsa katilim.Tarih
                    TalepMiktar = katilim.TalepMiktar,
                    KarOrani = karOrani,
                    IhaleSonucu = ihaleSonucu
                };
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> IhaleDetay(int id)
        {
            int eczaneId = 1; // Giriş yapan eczane
            
            // İhale bilgilerini al
            var ihale = await _ihaleService.GetByIdAsync(id);
            if (ihale == null)
            {
                TempData["ErrorMessage"] = "İhale bulunamadı.";
                return RedirectToAction("KatilabilecegiIhaleler");
            }

            // Bu ihalenin tüm katılımlarını al
            var tumKatilimlar = await _ihaleKatilimService.GetByIhaleIdAsync(id);
            
            // Kullanıcının bu ihaleye katılıp katılmadığını kontrol et
            var kullaniciKatilimi = tumKatilimlar.FirstOrDefault(k => k.EczaneId == eczaneId);
            bool katildiMi = kullaniciKatilimi != null;
            
            // Kullanıcının ticket durumunu kontrol et
            var eczane = await _eczaneService.GetByIdAsync(eczaneId);
            bool ticketYeterliMi = eczane.TicketAdet >= 1;

            // Kar oranı hesaplama
            decimal? karOrani = null;
            if (ihale.UrunIhaleFiyati > 0)
            {
                karOrani = ((ihale.PiyasaFiyati - ihale.UrunIhaleFiyati) / ihale.UrunIhaleFiyati) * 100;
            }

            // ViewModel oluştur
            var model = new IhaleDetayViewModel
            {
                Ihale = ihale,
                Katilimlar = tumKatilimlar,
                KatildiMi = katildiMi,
                TicketYeterliMi = ticketYeterliMi,
                KullaniciKatilimi = kullaniciKatilimi,
                KarOrani = karOrani,
                IhaleDurumu = ihale.BitisTarihi > DateTime.Now ? "Devam Ediyor" : "Bitti"
            };

            return View(model);
        }
    }
}

