using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;
using Newtonsoft.Json;

public class _BlogDetailAuthorCommentComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _BlogDetailAuthorCommentComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync("http://localhost:5035/api/Comment/CommentWithArticleAndAuthor");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var comments = JsonConvert.DeserializeObject<List<CommentWithArticleAndAuthorDto>>(json);

            var filtered = comments?.Where(c => c.ArticleId == id).ToList()
                        ?? new List<CommentWithArticleAndAuthorDto>();

            return View(filtered);
        }

        return View(new List<CommentWithArticleAndAuthorDto>());
    }
}