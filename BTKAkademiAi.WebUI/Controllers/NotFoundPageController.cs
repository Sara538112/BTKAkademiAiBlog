
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BTKAkademiAi.WebUI.Dtos.AboutDtos;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class NotFoundPageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NotFoundPageController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Page404()
        {
            Response.StatusCode = 404;
            return View();
        }
    }
}
