using Microsoft.AspNetCore.Mvc;

public class _LayoutNavbarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}