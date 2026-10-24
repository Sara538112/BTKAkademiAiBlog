using Microsoft.AspNetCore.Mvc;
public class _DefaultLatestPostComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}