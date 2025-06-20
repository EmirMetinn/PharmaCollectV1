using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.UI.Models.ViewModels;
using System.Threading.Tasks;

namespace PharmaCollectV1.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly IEczaneService _eczaneService;
        private readonly ISurucuService _surucuService;
        private readonly IUrunService _urunService;
        private readonly ISatisIlanService _satisIlanService;
        private readonly IIhaleService _ihaleService;
        private readonly ITedarikciService _tedarikciService;

        public HomeController(
            IEczaneService eczaneService,
            ISurucuService surucuService,
            IUrunService urunService,
            ISatisIlanService satisIlanService,
            IIhaleService ihaleService,
            ITedarikciService tedarikciService)
        {
            _eczaneService = eczaneService;
            _surucuService = surucuService;
            _urunService = urunService;
            _satisIlanService = satisIlanService;
            _ihaleService = ihaleService;
            _tedarikciService = tedarikciService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Tüm veriler
                var tumEczaneler = await _eczaneService.GetAllAsync();
                var bekleyenEczaneler = await _eczaneService.GetPendingBasvurularAsync();
                var tumSuruculer = await _surucuService.GetAllAsync();
                var tumUrunler = await _urunService.GetAllAsync();
                var tumSatisIlanlari = await _satisIlanService.GetAllAsync();
                var tumIhaleler = await _ihaleService.GetAllAsync();
                var tumTedarikci = await _tedarikciService.GetAllAsync();

                // Dashboard için istatistikleri topla
                var dashboardData = new AdminDashboardViewModel
                {
                    // Genel İstatistikler
                    ToplamEczane = tumEczaneler.Count(),
                    OnayBekleyenEczane = bekleyenEczaneler.Count(),
                    OnayliEczane = tumEczaneler.Count() - bekleyenEczaneler.Count(),
                    ToplamSurucu = tumSuruculer.Count(),
                    AktifSurucu = tumSuruculer.Count(), // Tüm sürücüler aktif kabul edilsin
                    ToplamTedarikci = tumTedarikci.Count(),
                    AktifTedarikci = tumTedarikci.Count(), // Tüm tedarikçiler aktif kabul edilsin
                    ToplamUrun = tumUrunler.Count(),
                    ToplamSatisIlani = tumSatisIlanlari.Count(),
                    AktifSatisIlani = tumSatisIlanlari.Where(x => x.AktifMi).Count(),
                    AktifIhale = tumIhaleler?.Count() ?? 0, // Aktif ihale sayısı (varsa)
                    
                    // Son eklenen veriler (en son 5 tanesi)
                    SonEczaneBasvurulari = bekleyenEczaneler.Take(5).ToList(),
                    SonSatisIlanlari = tumSatisIlanlari.Take(5).ToList(),
                    SonEklenenSuruculer = tumSuruculer.Take(5).ToList(),
                    SonEklenenTedarikci = tumTedarikci.Take(5).ToList(),
                    SonIhaleler = tumIhaleler != null ? tumIhaleler.Take(5).ToList() : new List<IhaleDTO>()
                };

                return View(dashboardData);
            }
            catch (Exception ex)
            {
                // Hata durumunda boş model döndür
                ViewBag.HataMesaji = "Dashboard verileri yüklenirken bir hata oluştu.";
                return View(new AdminDashboardViewModel());
            }
        }
    }
} 