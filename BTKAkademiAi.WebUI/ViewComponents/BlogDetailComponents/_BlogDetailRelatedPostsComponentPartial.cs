using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
public class _BlogDetailRelatedPostsComponentPartial : ViewComponent
{ private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailRelatedPostsComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5035/api/Blog/GetSomeLatestArticlesByCategory?categoryId={id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var blog = JsonConvert.DeserializeObject<List<ResultArticleDto>>(json);
            return View(blog);
        }

        return View(new List<ResultArticleDto>());
    }
}