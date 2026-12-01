using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using BTKAkademiAi.WebUI.Dtos.RegisterDtos;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using BTKAkademiAi.WebUI.Services;
using Newtonsoft.Json;


namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminArticleController : Controller{
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly OpenAiService _openAiService;
       
        public AdminArticleController(IHttpClientFactory httpClientFactory, IConfiguration configuration , OpenAiService openAiService)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _openAiService= openAiService;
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
        public async Task<IActionResult> CreateArticle()
        {
            var client = _httpClientFactory.CreateClient();

            var responseMassages = await client.GetAsync("http://localhost:5035/api/Categories");
            var jsonData = await responseMassages.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
            ViewBag.values = values
                .Select(x => new SelectListItem(x.categoryName, x.categoryId.ToString()))
                .ToList();

            var authorResponse = await client.GetAsync("http://localhost:5035/api/Registers");
            var authorJson = await authorResponse.Content.ReadAsStringAsync();
            var authors = JsonConvert.DeserializeObject<List<UserRegisterDto>>(authorJson);
            ViewBag.Authors = authors
                .Select(x => new SelectListItem($"{x.Name} {x.Surname}", x.Id))
                .ToList();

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

            ViewBag.Error = await response.Content.ReadAsStringAsync();

            // GET'teki dropdown kodunun aynısı
            var responseMassages = await client.GetAsync("http://localhost:5035/api/Categories");
            var jsonCategories = await responseMassages.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonCategories);
            ViewBag.values = values
                .Select(x => new SelectListItem(x.categoryName, x.categoryId.ToString()))
                .ToList();

            var authorResponse = await client.GetAsync("http://localhost:5035/api/Registers");
            var authorJson = await authorResponse.Content.ReadAsStringAsync();
            var authors = JsonConvert.DeserializeObject<List<UserRegisterDto>>(authorJson);
            ViewBag.Authors = authors
                .Select(x => new SelectListItem($"{x.Name} {x.Surname}", x.Id))
                .ToList();

            return View(createArticleDto);
        }

        [HttpGet]
        public IActionResult GetArticle(int x)
        {
            return View();
        }

        [HttpGet]
        public IActionResult GenerateArticle(){
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateArticle(string topic)
        {
            ViewBag.Topic = topic;

            if (string.IsNullOrWhiteSpace(topic))
            {
                ViewBag.Error = "Lütfen bir makale konusu giriniz.";
                return View();
            }

            try
            {
                var article = await _openAiService.GenerateArticleAsync(topic);

                ViewBag.Article = article;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateArticle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5035/api/Blog/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("ArticleList");

            var content = await response.Content.ReadAsStringAsync();
            var article = JsonConvert.DeserializeObject<UpdateArticleDto>(content);
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateArticle(UpdateArticleDto updateArticleDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateArticleDto);
            var stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PutAsync("http://localhost:5035/api/Blog", stringContent);
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"PUT -> {(int)response.StatusCode} {body}");   // test bitince sil

            if (response.IsSuccessStatusCode)
                return RedirectToAction("ArticleList");

            ModelState.AddModelError("", "Güncelleme başarısız: " + body);
            return View(updateArticleDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/Blog/{id}");
            Console.WriteLine($"DELETE {id} -> {(int)response.StatusCode}");   // test bitince sil

            if (!response.IsSuccessStatusCode)
                TempData["Error"] = "Makale silinemedi.";

            return RedirectToAction("ArticleList");
        }


    }
}