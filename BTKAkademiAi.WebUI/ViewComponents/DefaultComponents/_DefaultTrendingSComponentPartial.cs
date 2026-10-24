using Microsoft.AspNetCore.Mvc;
public class _DefaultTrendingSComponentPartial : ViewComponent{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}