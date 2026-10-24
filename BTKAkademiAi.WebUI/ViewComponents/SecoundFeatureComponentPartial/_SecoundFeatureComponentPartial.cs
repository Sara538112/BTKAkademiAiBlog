using Microsoft.AspNetCore.Mvc;
public class _SecoundFeatureComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}