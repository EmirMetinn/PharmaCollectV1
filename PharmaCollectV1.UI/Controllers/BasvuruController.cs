using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace PharmaCollectV1.UI.Controllers
{
    public class BasvuruController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IIlService _ilService;
        private readonly IIlceService _ilceService;
        private readonly IEczaneService _eczaneService;

        public BasvuruController(
            IEczaneService eczaneService,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IIlService ilService,
            IIlceService ilceService)
        {
            _eczaneService = eczaneService;
            _userManager = userManager;
            _roleManager = roleManager;
            _ilService = ilService;
            _ilceService = ilceService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EczaneBasvurusu(string email, string sifre, string eczaneAdi, 
            string sahipAdSoyad, string telefon, string adres, string il, string ilce)
        {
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
                // 1. Kullanıcıyı oluştur
                var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var userResult = await _userManager.CreateAsync(user, sifre);
                if (!userResult.Succeeded)
                {
                    TempData["HataMesaji"] = string.Join(" ", userResult.Errors.Select(e => e.Description));
                    return View("Index");
                }

                // 2. Rolü ata
                if (!await _roleManager.RoleExistsAsync("Eczane"))
                    await _roleManager.CreateAsync(new IdentityRole("Eczane"));
                await _userManager.AddToRoleAsync(user, "Eczane");

                // 3. Il ve ilçe ID'lerini bul
                var ilDto = await _ilService.GetByNameAsync(il);
                if (ilDto == null)
                {
                    TempData["HataMesaji"] = "İl bulunamadı.";
                    return View("Index");
                }
                var ilceDto = await _ilceService.GetByNameAndIlIdAsync(ilce, ilDto.Id);
                if (ilceDto == null)
                {
                    TempData["HataMesaji"] = "İlçe bulunamadı.";
                    return View("Index");
                }

                // 4. Eczane kaydını oluştur
                var eczaneDto = new EczaneDTO
                {
                    EczaneAdi = eczaneAdi,
                    SahipAdSoyad = sahipAdSoyad,
                    Telefon = telefon,
                    Adres = adres,
                    IlceId = ilceDto.Id,
                    EPosta = email,
                    KullaniciId = user.Id
                };
                await _eczaneService.AddAsync(eczaneDto);

                TempData["BasariMesaji"] = $"Sayın {sahipAdSoyad}, başvurunuz başarıyla alınmıştır! En kısa sürede size dönüş yapılacaktır.";
                TempData["EczaneAdi"] = eczaneAdi;
                TempData["SahipAdi"] = sahipAdSoyad;
                TempData["Email"] = email;
                TempData["Bolge"] = $"{il} - {ilce}";

                return RedirectToAction("BasvuruTamamlandi");
            }
            catch (Exception ex)
            {
                TempData["HataMesaji"] = "Başvuru işlemi sırasında bir hata oluştu. Lütfen tekrar deneyiniz.";
                return View("Index");
            }
        }

        public IActionResult BasvuruTamamlandi()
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