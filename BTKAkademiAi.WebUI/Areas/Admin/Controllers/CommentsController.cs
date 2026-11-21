using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
   
   [Area("Admin")]
    public class CommentsController : Controller
    {
    private readonly IHttpClientFactory _httpClientFactory;

        public CommentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> CommentList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Comment/CommentWithArticleAndAuthor");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var comments = JsonConvert.DeserializeObject<List<CommentWithArticleAndAuthorDto>>(content);
                return View(comments);
            }
            else
            {
                // Handle error response
                return View(new List<CommentWithArticleAndAuthorDto>());
            }
        }
    }
}