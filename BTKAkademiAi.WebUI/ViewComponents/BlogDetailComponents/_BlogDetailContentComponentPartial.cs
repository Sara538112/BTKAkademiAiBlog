using Microsoft.AspNetCore.Mvc;
public class _BlogDetailContentComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}