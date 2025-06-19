using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IEczaneService _eczaneService;

        public LoginController(IEczaneService eczaneService)
        {
            _eczaneService = eczaneService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string eczaneAdi)
        {
            if (string.IsNullOrEmpty(eczaneAdi))
            {
                TempData["ErrorMessage"] = "Lütfen eczane adını giriniz.";
                return View();
            }

            try
            {
                // Basit bir şekilde eczane adına göre login yap
                var eczaneler = await _eczaneService.GetAllAsync();
                var eczane = eczaneler.FirstOrDefault(e => e.EczaneAdi.ToLower().Contains(eczaneAdi.ToLower()));

                if (eczane == null)
                {
                    TempData["ErrorMessage"] = "Eczane bulunamadı.";
                    return View();
                }

                // Claims oluştur
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, eczane.Id.ToString()),
                    new Claim(ClaimTypes.Name, eczane.EczaneAdi),
                    new Claim(ClaimTypes.Email, eczane.EPosta ?? ""),
                    new Claim(ClaimTypes.Role, UserRoles.Eczane), // Eczane rolü
                    new Claim("EczaneId", eczane.Id.ToString()),
                    new Claim("EczaneAdi", eczane.EczaneAdi),
                    new Claim("UyelikTipi", eczane.UyelikTipi ?? "Standart")
                };

                var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                };

                await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

                // Session'a da kaydet (backward compatibility için)
                HttpContext.Session.SetString("EczaneId", eczane.Id.ToString());
                HttpContext.Session.SetString("EczaneAdi", eczane.EczaneAdi);
                HttpContext.Session.SetString("EczaneUyelikTipi", eczane.UyelikTipi ?? "Standart");

                TempData["SuccessMessage"] = $"Hoş geldiniz, {eczane.EczaneAdi}!";
                return RedirectToAction("Profile", "Eczane", new { area = "Eczane" });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Giriş yaparken hata oluştu: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            HttpContext.Session.Clear();
            TempData["InfoMessage"] = "Başarıyla çıkış yaptınız.";
            return RedirectToAction("Index", "Home");
        }
    }
} 