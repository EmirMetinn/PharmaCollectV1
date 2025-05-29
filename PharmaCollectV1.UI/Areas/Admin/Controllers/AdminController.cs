using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.UI.ViewModels.Admin;
using AutoMapper;
using PharmaCollectV1.BL.DTOs.Identity;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AccountService _accountService;
        private readonly IMapper _mapper;

        public AdminController(AccountService accountService, IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> PendingEczaneler()
        {
            var pendingEczaneler = await _accountService.GetPendingEczanelerAsync();
            return View(pendingEczaneler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveEczane(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "E-posta adresi geçersiz";
                return RedirectToAction("PendingEczaneler");
            }

            var result = await _accountService.ApproveEczaneAsync(email);
            
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction("PendingEczaneler");
        }

        [HttpGet]
        public IActionResult CreateSurucu()
        {
            return View(new SurucuCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSurucu(SurucuCreateViewModel createViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(createViewModel);
            }

            var createDto = _mapper.Map<SurucuCreateDto>(createViewModel);
            var result = await _accountService.CreateSurucuAsync(createDto);
            
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return View(createViewModel);
        }

        [HttpGet]
        public IActionResult ManageUsers()
        {
            // Kullanıcı yönetimi sayfası
            return View();
        }

        [HttpGet]
        public IActionResult SystemSettings()
        {
            // Sistem ayarları sayfası
            return View();
        }

        [HttpGet]
        public IActionResult Reports()
        {
            // Raporlar sayfası
            return View();
        }
    }
} 