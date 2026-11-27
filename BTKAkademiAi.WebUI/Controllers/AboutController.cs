
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BTKAkademiAi.WebUI.Dtos.AboutDtos;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class AboutController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AboutController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "http://localhost:5035/api/About");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var aboutData = JsonConvert.DeserializeObject<ResultAboutDto>(content);

                return View(aboutData ?? new ResultAboutDto());
            }

            return View(new ResultAboutDto());
        }
    }
}
