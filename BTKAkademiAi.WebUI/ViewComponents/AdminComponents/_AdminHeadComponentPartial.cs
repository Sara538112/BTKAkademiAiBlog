using Microsoft.AspNetCore.Mvc;

namespace BTKAkademiAi.WebUI.ViewComponents.AdminComponents
{
    public class _AdminHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}