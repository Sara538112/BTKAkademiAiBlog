using Microsoft.AspNetCore.Mvc;
public class _DefaultFooterComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}