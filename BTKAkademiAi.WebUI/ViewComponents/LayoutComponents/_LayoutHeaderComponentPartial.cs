using BTKAkademiAi.WebUI.Dtos.SliderCarouselDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.ViewComponents
{   
    public class _LayoutHeaderComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _LayoutHeaderComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = new List<ResultSliderCarouselDto>();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("http://localhost:5035/api/SliderCarousel");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    items = JsonConvert.DeserializeObject<List<ResultSliderCarouselDto>>(content) ?? new();
                }
            }
            catch
            {
            }

            return View(items);
        }
    }
}