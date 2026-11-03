using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.ViewComponents.TradingVideoComponents
{
    public class _TradingVedioListComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _TradingVedioListComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/TradingVideo");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var tradingVideos = JsonConvert.DeserializeObject<List<ResultTradingVideoDto>>(content);
                return View(tradingVideos);
            }
            else
            {
                // Handle error response
                return View(new List<ResultTradingVideoDto>());
            }
        }
    }
}