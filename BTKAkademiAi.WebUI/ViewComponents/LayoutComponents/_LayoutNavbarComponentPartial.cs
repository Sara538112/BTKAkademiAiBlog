using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Newtonsoft.Json;

public class _LayoutNavbarComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

        public _LayoutNavbarComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = new List<ResultCategoryDto>();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("http://localhost:5035/api/Categories");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    items = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(content) ?? new();
                }
            }
            catch
            {
            }

            return View(items);
        }
}