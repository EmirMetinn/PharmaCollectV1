using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using System.Linq;
using System.Threading.Tasks;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class SurucuController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ISurucuService _surucuService;

        public SurucuController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ISurucuService surucuService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _surucuService = surucuService;
        }

        // Sürücüleri listele
        public async Task<IActionResult> Index()
        {
            var suruculer = await _surucuService.GetAllAsync();
            return View(suruculer);
        }

        // Yeni sürücü ekle (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Yeni sürücü ekle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string password, string adSoyad, string telefon)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(adSoyad))
            {
                ModelState.AddModelError("", "E-posta, şifre ve ad soyad zorunludur.");
                return View();
            }
            var user = new IdentityUser { UserName = email, Email = email };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync("Sürücü"))
                    await _roleManager.CreateAsync(new IdentityRole("Sürücü"));
                await _userManager.AddToRoleAsync(user, "Sürücü");
                var surucuDto = new SurucuDTO
                {
                    AdSoyad = adSoyad,
                    Telefon = telefon,
                    KullaniciId = user.Id
                };
                await _surucuService.AddAsync(surucuDto);
                return RedirectToAction("Index");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View();
        }

        // Sürücü güncelle (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var surucu = await _surucuService.GetByIdAsync(id);
            if (surucu == null)
                return NotFound();
            return View(surucu);
        }

        // Sürücü güncelle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SurucuDTO surucuDto, string yeniSifre, string sifreTekrar)
        {
            // EPosta alanı sadece gösterim için, validasyona dahil edilmemeli
            ModelState.Remove("EPosta");
            if (!ModelState.IsValid)
                return View(surucuDto);

            // Şifre değiştirme kontrolü
            if (!string.IsNullOrWhiteSpace(yeniSifre))
            {
                if (yeniSifre != sifreTekrar)
                {
                    ModelState.AddModelError("", "Şifreler eşleşmiyor!");
                    return View(surucuDto);
                }

                if (yeniSifre.Length < 4)
                {
                    ModelState.AddModelError("", "Şifre en az 4 karakter olmalıdır!");
                    return View(surucuDto);
                }

                // Identity kullanıcısının şifresini güncelle
                if (!string.IsNullOrEmpty(surucuDto.KullaniciId))
                {
                    var user = await _userManager.FindByIdAsync(surucuDto.KullaniciId);
                    if (user != null)
                    {
                        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                        var result = await _userManager.ResetPasswordAsync(user, token, yeniSifre);
                        if (!result.Succeeded)
                        {
                            foreach (var error in result.Errors)
                                ModelState.AddModelError("", error.Description);
                            return View(surucuDto);
                        }
                    }
                }
                else
                {
                    // Kullanıcı yoksa yeni oluştur
                    if (!string.IsNullOrWhiteSpace(surucuDto.EPosta))
                    {
                        var user = new IdentityUser { UserName = surucuDto.EPosta, Email = surucuDto.EPosta };
                        var result = await _userManager.CreateAsync(user, yeniSifre);
                        if (result.Succeeded)
                        {
                            if (!await _roleManager.RoleExistsAsync("Sürücü"))
                                await _roleManager.CreateAsync(new IdentityRole("Sürücü"));
                            await _userManager.AddToRoleAsync(user, "Sürücü");
                            surucuDto.KullaniciId = user.Id;
                        }
                        else
                        {
                            foreach (var error in result.Errors)
                                ModelState.AddModelError("", error.Description);
                            return View(surucuDto);
                        }
                    }
                }
            }

            await _surucuService.UpdateAsync(surucuDto);
            return RedirectToAction("Index");
        }

        // Sürücü sil (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var surucu = await _surucuService.GetByIdAsync(id);
            if (surucu == null)
                return NotFound();
            return View(surucu);
        }

        // Sürücü sil (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var surucu = await _surucuService.GetByIdAsync(id);
            if (surucu == null)
                return NotFound();
            await _surucuService.DeleteAsync(id);
            // İlgili kullanıcıyı da sil
            if (!string.IsNullOrEmpty(surucu.KullaniciId))
            {
                var user = await _userManager.FindByIdAsync(surucu.KullaniciId);
                if (user != null)
                    await _userManager.DeleteAsync(user);
            }
            return RedirectToAction("Index");
        }
    }
} 