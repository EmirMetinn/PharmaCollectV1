using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;

namespace PharmaCollectV1.UI.Components
{
    public class BildirimViewComponent : ViewComponent
    {
        private readonly IBildirimService _bildirimService;

        public BildirimViewComponent(IBildirimService bildirimService)
        {
            _bildirimService = bildirimService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Session'dan eczane ID'si almaya çalış
            var sessionEczaneId = ViewContext.HttpContext.Session.GetString("EczaneId");
            int eczaneId = !string.IsNullOrEmpty(sessionEczaneId) && int.TryParse(sessionEczaneId, out int id) ? id : 1;
            
            var list = await _bildirimService.GetByEczaneIdAsync(eczaneId);
            return View(list);
        }
    }
}
