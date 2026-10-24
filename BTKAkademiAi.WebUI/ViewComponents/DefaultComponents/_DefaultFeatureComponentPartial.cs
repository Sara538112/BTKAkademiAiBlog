using Microsoft.AspNetCore.Mvc;
public class _DefaultFeatureComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}