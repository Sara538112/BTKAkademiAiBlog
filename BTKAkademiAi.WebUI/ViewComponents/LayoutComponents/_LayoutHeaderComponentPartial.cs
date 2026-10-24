using Microsoft.AspNetCore.Mvc;
public class _LayoutHeaderComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}