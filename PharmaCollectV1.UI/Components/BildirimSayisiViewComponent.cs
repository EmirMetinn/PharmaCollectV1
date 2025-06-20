using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;

namespace PharmaCollectV1.UI.Components
{
    public class BildirimSayisiViewComponent : ViewComponent
    {
        private readonly IBildirimService _bildirimService;

        public BildirimSayisiViewComponent(IBildirimService bildirimService)
        {
            _bildirimService = bildirimService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Session'dan eczane ID'si almaya çalış
            var sessionEczaneId = ViewContext.HttpContext.Session.GetString("EczaneId");
            int eczaneId = !string.IsNullOrEmpty(sessionEczaneId) && int.TryParse(sessionEczaneId, out int id) ? id : 1;
            
            var bildirimler = await _bildirimService.GetByEczaneIdAsync(eczaneId);
            
            // Okunmamış bildirimlerin sayısını hesapla
            int okunmamisSayisi = bildirimler.Where(x => !x.OkunduMu).Count();
            
            return View(okunmamisSayisi);
        }
    }
} 