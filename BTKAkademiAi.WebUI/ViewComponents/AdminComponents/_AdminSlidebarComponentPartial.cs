using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.ViewComponents.AdminComponents
{
    public class _AdminSlidebarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}