using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminChatController : Controller
    {
        public IActionResult Index(){
             return View();
        }

    }
}