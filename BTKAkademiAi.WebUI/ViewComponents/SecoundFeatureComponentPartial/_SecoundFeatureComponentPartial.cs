using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Newtonsoft.Json;

public class _SecoundFeatureComponentPartial : ViewComponent
{
   private readonly IHttpClientFactory _httpClientFactory;

    public _SecoundFeatureComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();

        var listResponse = await client.GetAsync("http://localhost:5035/api/Blog/GetRandomArticles");
        if (listResponse.IsSuccessStatusCode)
        {
            var json = await listResponse.Content.ReadAsStringAsync();
            ViewBag.RandomByCategories = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json);
        }

        var categoryResponse = await client.GetAsync(
            "http://localhost:5035/api/Categories/CategoryArticleCounts");

        var categoryJson = await categoryResponse.Content.ReadAsStringAsync();

        Console.WriteLine("CATEGORY STATUS: " + categoryResponse.StatusCode);
        Console.WriteLine("CATEGORY ERROR: " + categoryJson);

        if (categoryResponse.IsSuccessStatusCode)
        {
            ViewBag.CategoryCounts =
                JsonConvert.DeserializeObject<List<ResultCategoryArticleCountDto>>(categoryJson)
                ?? new List<ResultCategoryArticleCountDto>();
        }
        else
        {
            ViewBag.CategoryCounts = new List<ResultCategoryArticleCountDto>();
        }

        return View();
    }
}