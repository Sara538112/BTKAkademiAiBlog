using Microsoft.AspNetCore.Mvc;
public class _SubFeatureComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}