using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.Controllers{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}