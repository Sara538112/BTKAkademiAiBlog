using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.ViewComponents.AdminComponents
{
    public class _AdminHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}