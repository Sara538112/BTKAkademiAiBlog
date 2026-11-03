using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultTradingVideoComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultTradingVideoComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/TradingVideo/GetTradingFeaturedVideo");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var tradingVideo = JsonConvert.DeserializeObject<ResultTradingVideoDto>(content);
                return View(tradingVideo);
            }

            return View();
        }
        }
    }
