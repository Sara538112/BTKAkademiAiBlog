using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _BlogDetailPostComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailPostComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5035/api/Blog/GetPrevNext/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<PrevNextArticleDto>(json);
            return View(value);
        }

        return View(new PrevNextArticleDto());
    }
}