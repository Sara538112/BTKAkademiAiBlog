using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.Controllers{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}