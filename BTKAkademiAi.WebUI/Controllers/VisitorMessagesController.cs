using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using BTKAkademiAi.WebUI.Dtos.MessageDtos;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class VisitorMessagesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public VisitorMessagesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ContactUs(CreateMessageDto visitorMessageDto)
        {
            var client = _httpClientFactory.CreateClient();

            var jsonData = JsonConvert.SerializeObject(visitorMessageDto);
            StringContent content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync(
                "http://localhost:5035/api/VisitorMessages",
                content
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Mesajınız başarıyla gönderildi!";
                return RedirectToAction("ContactUs");
            }

            ModelState.AddModelError("", "Mesajınız gönderilemedi.");
            return View(visitorMessageDto);
        }
    }
}