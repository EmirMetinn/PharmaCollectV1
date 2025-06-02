using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PharmaCollectV1.UI.Controllers
{
    internal class BasvuruController : Controller
    {
        private readonly IEczaneService _eczaneService;

        internal BasvuruController(IEczaneService eczaneService)
        {
            _eczaneService = eczaneService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        internal async Task<IActionResult> EczaneBasvurusu(string email, string sifre, string eczaneAdi, 
            string sahipAdSoyad, string telefon, string adres, string il, string ilce)
        {
            // Form doğrulaması
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre) || 
                string.IsNullOrEmpty(eczaneAdi) || string.IsNullOrEmpty(sahipAdSoyad) ||
                string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(adres) || 
                string.IsNullOrEmpty(il) || string.IsNullOrEmpty(ilce))
            {
                TempData["HataMesaji"] = "Lütfen tüm zorunlu alanları doldurunuz.";
                return View("Index");
            }

            try
            {
                // TODO: Identity sistemi entegrasyonu sonrası gerçek kayıt işlemi
                // 1. Kullanıcı kaydı (Identity)
                // 2. Eczane kaydı (EczaneService)
                // 3. Email doğrulama gönderimi

                // EczaneDTO oluştur (Identity sonrası kullanılacak)
                var eczaneDto = new EczaneDTO
                {
                    EczaneAdi = eczaneAdi,
                    SahipAdSoyad = sahipAdSoyad,
                    Telefon = telefon,
                    Adres = adres,
                    // TODO: Il ve Ilce ID'lerini almak için IlService ve IlceService kullan
                    // IlceId = await GetIlceIdAsync(il, ilce),
                    EPosta = email,
                    // TODO: Identity'den gelecek
                    // KullaniciId = userId
                };

                // TODO: Gerçek kayıt işlemi (Identity sonrası)
                // var sonuc = await _eczaneService.CreateAsync(eczaneDto);

                // Geçici başarı mesajı
                TempData["BasariMesaji"] = $"Sayın {sahipAdSoyad}, başvurunuz başarıyla alınmıştır! En kısa sürede size dönüş yapılacaktır.";
                TempData["EczaneAdi"] = eczaneAdi;
                TempData["SahipAdi"] = sahipAdSoyad;
                TempData["Email"] = email;
                TempData["Bolge"] = $"{il} - {ilce}";

                return RedirectToAction("BasvuruTamamlandi");
            }
            catch (Exception ex)
            {
                // Hata loglaması (TODO: Logger entegrasyonu)
                TempData["HataMesaji"] = "Başvuru işlemi sırasında bir hata oluştu. Lütfen tekrar deneyiniz.";
                return View("Index");
            }
        }

        internal IActionResult BasvuruTamamlandi()
        {
            // Eğer TempData boşsa, direkt başvuru sayfasına yönlendir
            if (TempData["BasariMesaji"] == null)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // TODO: Identity sonrası eklenecek helper metodlar
        // private async Task<int> GetIlceIdAsync(string ilAdi, string ilceAdi)
        // {
        //     var il = await _ilService.GetByNameAsync(ilAdi);
        //     var ilce = await _ilceService.GetByNameAndIlIdAsync(ilceAdi, il.Id);
        //     return ilce.Id;
        // }
    }
} 