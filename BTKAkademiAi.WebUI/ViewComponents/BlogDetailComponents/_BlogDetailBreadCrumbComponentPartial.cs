using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _BlogDetailBreadCrumbComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailBreadCrumbComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5035/api/Blog/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var blog = JsonConvert.DeserializeObject<ResultArticleDto>(json);
            return View(blog);
        }

        return View(new ResultArticleDto());
    }
}