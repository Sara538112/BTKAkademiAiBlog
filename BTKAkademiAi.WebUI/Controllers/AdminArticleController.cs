using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class AdminArticleController : Controller{
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminArticleController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> ArticleList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Blog");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var articles = JsonConvert.DeserializeObject<List<ResultArticleDto>>(content);
                return View(articles);
            }
            else
            {
                // Handle error response
                return View(new List<ResultArticleDto>());
            }
        }

        [HttpGet]
        public IActionResult CreateArticle()
        {
            return View(new CreateArticleDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateArticle(CreateArticleDto createArticleDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createArticleDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/Blog", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("ArticleList");
            }
            return View(createArticleDto);
        }

        [HttpGet]
        public IActionResult GetArticle(int x)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateArticle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Blog");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var articles = JsonConvert.DeserializeObject<List<UpdateArticleDto>>(content);
                var article = articles?.Find(x => x.ArticleId == id);
                if (article != null)
                {
                    return View(article);
                }
            }
            return RedirectToAction("ArticleList");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateArticle(UpdateArticleDto updateArticleDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateArticleDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5035/api/Blog?id={updateArticleDto.ArticleId}", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("ArticleList");
            }
            return View(updateArticleDto);
        }

        [HttpGet("Article/DeleteArticle/{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/Blog?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Makale silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("ArticleList");

        }

    }
}