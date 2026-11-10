using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.Controllers{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}