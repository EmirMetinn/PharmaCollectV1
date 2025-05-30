using Microsoft.AspNetCore.Mvc;

namespace PharmaCollectV1.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
