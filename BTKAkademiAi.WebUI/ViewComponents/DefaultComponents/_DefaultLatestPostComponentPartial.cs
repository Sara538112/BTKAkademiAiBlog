using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _DefaultLatestPostComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _DefaultLatestPostComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();

        var latestResponse = await client.GetAsync("http://localhost:5035/api/Blog/GetLastestArticles");
        if (latestResponse.IsSuccessStatusCode)
        {
            var json = await latestResponse.Content.ReadAsStringAsync();
            ViewBag.LatestArticle = JsonConvert.DeserializeObject<ResultArticleDto>(json);
        }

        var byCategoryResponse = await client.GetAsync("http://localhost:5035/api/Blog/GetLatestArticlesByCategory");
        if (byCategoryResponse.IsSuccessStatusCode)
        {
            var json = await byCategoryResponse.Content.ReadAsStringAsync();
            ViewBag.LatestByCategories = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json);
        }

        return View();
    }

} 