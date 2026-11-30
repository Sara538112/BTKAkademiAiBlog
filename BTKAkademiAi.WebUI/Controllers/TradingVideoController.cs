using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Models;
using BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Controllers{
    public class TradingVideoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TradingVideoController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> TradingVideoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/TradingVideo");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<ResultTradingVideoDto>>(content);
                return View(users);
            }
            else
            {
                // Handle error response
                return View(new List<ResultTradingVideoDto>());
            }
        }

        public async Task<IActionResult> AllVideos()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/TradingVideo");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var videos = JsonConvert.DeserializeObject<List<ResultTradingVideoDto>>(content);
                return View(videos);
            }
            return View(new List<ResultTradingVideoDto>());
        }
    }
}