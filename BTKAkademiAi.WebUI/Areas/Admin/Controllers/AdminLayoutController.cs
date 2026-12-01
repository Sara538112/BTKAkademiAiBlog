using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
    [Area("Admin")]
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}