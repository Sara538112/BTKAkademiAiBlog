using Microsoft.AspNetCore.Mvc;
namespace BTKAkademiAi.WebUI.ViewComponents.BlogDetailComponents
{
    public class _BlogDetailPostComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}