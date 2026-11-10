using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.ViewComponents.AdminComponents
{
    public class _AdminSwitcherComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}