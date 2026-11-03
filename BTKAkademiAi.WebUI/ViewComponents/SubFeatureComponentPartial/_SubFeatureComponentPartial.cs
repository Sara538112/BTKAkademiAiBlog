using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _SubFeatureComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _SubFeatureComponentPartial(IHttpClientFactory httpClientFactory)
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

        var shortlistResponse = await client.GetAsync("http://localhost:5035/api/Blog/GetRecentArticles");
        if (shortlistResponse.IsSuccessStatusCode)
        {
            var json = await shortlistResponse.Content.ReadAsStringAsync();
            ViewBag.RecentArticles = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json);
        }

        var singleResponse = await client.GetAsync("http://localhost:5035/api/Blog/GetRandomArticle");
        if (singleResponse.IsSuccessStatusCode)
        {
            var json = await singleResponse.Content.ReadAsStringAsync();
            ViewBag.RandomArticle = JsonConvert.DeserializeObject<ResultArticleDto>(json);
        }

        return View();
    }
} 