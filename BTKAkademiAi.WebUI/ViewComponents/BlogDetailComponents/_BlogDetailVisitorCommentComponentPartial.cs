using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;
using Newtonsoft.Json;

public class _BlogDetailVisitorCommentComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailVisitorCommentComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5035/api/Comment/VisitorComments/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return View(JsonConvert.DeserializeObject<List<ResultVisitorCommentDto>>(json));
        }
        return View(new List<ResultVisitorCommentDto>());
    }
}