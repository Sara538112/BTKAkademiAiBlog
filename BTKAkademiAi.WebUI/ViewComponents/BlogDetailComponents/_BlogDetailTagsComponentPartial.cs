using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Newtonsoft.Json;

public class _BlogDetailTagsComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailTagsComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();

        var responseMessage = await client.GetAsync(
            "http://localhost:5035/api/Categories?id={id}");

        if (responseMessage.IsSuccessStatusCode)
        {
            var jsonData = await responseMessage.Content.ReadAsStringAsync();

            var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);

            return View(values ?? new List<ResultCategoryDto>());
        }

        return View(new List<ResultCategoryDto>());
    }
}