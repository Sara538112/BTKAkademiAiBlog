using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _BlogDetailLatestNewsComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailLatestNewsComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();

        var response = await client.GetAsync("http://localhost:5035/api/Blog/GetLatestArticlesByCategory");

        var articles = new List<ResultArticleDto>();
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            articles = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json)
                       ?? new List<ResultArticleDto>();
        }

        var ordered = articles.OrderByDescending(x => x.CreatedDate).ToList();

        ViewBag.LatestArticle = ordered.FirstOrDefault();               // büyük makale
        ViewBag.LatestByCategories = ordered.Skip(1).Take(4).ToList();  // sağ liste

        return View();
    }
}