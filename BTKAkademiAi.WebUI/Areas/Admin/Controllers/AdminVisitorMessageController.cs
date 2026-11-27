using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.MessageDtos;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminVisitorMessageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminVisitorMessageController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> VisitorMessageList()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "http://localhost:5035/api/VisitorMessages");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();

                var values = JsonConvert.DeserializeObject<List<ResultMessageDto>>(jsonData);

                return View(values ?? new List<ResultMessageDto>());
            }

            return View(new List<ResultMessageDto>());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReadStatus(int id, bool isRead)
        {
            var client = _httpClientFactory.CreateClient();

            var jsonData = JsonConvert.SerializeObject(isRead);

            var content = new StringContent(
                jsonData,
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PutAsync(
                $"http://localhost:5035/api/VisitorMessages/{id}/ReadStatus",
                content
            );

            return RedirectToAction("VisitorMessageList");
        }
    }
}