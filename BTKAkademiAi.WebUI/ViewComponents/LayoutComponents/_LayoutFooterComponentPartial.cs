using Microsoft.AspNetCore.Mvc;
public class _LayoutFooterComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}