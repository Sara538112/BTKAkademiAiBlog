using System.Net.Http.Json;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Mvc;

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
        var categories = await client.GetFromJsonAsync<List<ResultCategoryDto>>(
            "http://localhost:5035/api/Categories/GetSomeCategories"); // çalışan adresini yaz

        return View(categories ?? new List<ResultCategoryDto>());
    }
}