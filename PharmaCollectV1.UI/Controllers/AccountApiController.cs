using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace PharmaCollectV1.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    [Produces("application/json")]
    public class AccountApiController : ControllerBase
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEczaneService _eczaneService;

        public AccountApiController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, IEczaneService eczaneService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _eczaneService = eczaneService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password, [FromForm] bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Ok(new { success = false, message = "Kullanıcı adı veya şifre hatalı." });

            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                    return Ok(new { success = false, message = "Hesabınız kilitlenmiş. Lütfen daha sonra tekrar deneyin." });
                return Ok(new { success = false, message = "Kullanıcı adı veya şifre hatalı." });
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Eczane"))
            {
                var eczane = await _eczaneService.GetByKullaniciIdAsync(user.Id);
                if (eczane == null)
                {
                    await _signInManager.SignOutAsync();
                    return Ok(new { success = false, message = "Eczane kaydınız bulunamadı. Lütfen başvuru yapınız veya destek ile iletişime geçiniz." });
                }
                if (!eczane.OnaylandiMi)
                {
                    await _signInManager.SignOutAsync();
                    return Ok(new { success = false, message = "Hesabınız henüz admin tarafından onaylanmadı." });
                }
                return Ok(new { success = true, redirect = "/Eczane/AnaSayfa" });
            }
            else if (roles.Contains("Admin"))
            {
                return Ok(new { success = true, redirect = "/Admin/Home" });
            }
            else if (roles.Contains("Sürücü"))
            {
                return Ok(new { success = true, redirect = "/Surucu/AnaSayfa" });
            }
            // Diğer roller için ana sayfa
            return Ok(new { success = true, redirect = "/" });
        }
    }
} 