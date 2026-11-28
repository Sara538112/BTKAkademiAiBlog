using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class _BlogDetailRelatedPostsComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailRelatedPostsComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();

        // 1) Açık olan makaleyi çek, kategorisini öğren
        var articleResponse = await client.GetAsync($"http://localhost:5035/api/Blog/{id}");
        if (!articleResponse.IsSuccessStatusCode)
            return View(new List<ResultArticleDto>());

        var article = JsonConvert.DeserializeObject<ResultArticleDto>(
            await articleResponse.Content.ReadAsStringAsync());

        if (article == null)
            return View(new List<ResultArticleDto>());

        // 2) Aynı kategorideki diğer makaleler (açık olan makale hariç)
        var response = await client.GetAsync(
            $"http://localhost:5035/api/Blog/GetSomeLatestArticlesByCategory?categoryId={article.CategoryId}&excludeId={id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var blog = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json);
            return View(blog);
        }

        return View(new List<ResultArticleDto>());
    }
}