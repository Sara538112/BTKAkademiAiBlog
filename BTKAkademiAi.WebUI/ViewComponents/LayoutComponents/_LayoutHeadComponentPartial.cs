using Microsoft.AspNetCore.Mvc;
namespace BTKAkademiAi.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}