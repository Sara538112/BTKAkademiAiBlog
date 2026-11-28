using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;
using System.Linq;

namespace BTKAkademiAi.WebUI.Controllers{
    public class CategoryController : Controller
    {
 
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> Category()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Categories");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var categories = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(content);
                return View(categories);
            }
            else
            {
                // Handle error response
                return View(new List<ResultCategoryDto>());
            }
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View(new CreateCategoryDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCategoryDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/Categories", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Category");
            }
            return View(createCategoryDto);
        }

        [HttpGet]
        public IActionResult GetCategory(int x)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Categories");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var categories = JsonConvert.DeserializeObject<List<UpdateCategoryDto>>(content);
                var category = categories?.Find(x => x.categoryId == id);
                if (category != null)
                {
                    return View(category);
                }
            }
            return RedirectToAction("Category");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateCategoryDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5035/api/Categories?id={updateCategoryDto.categoryId}", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Category");
            }
            return View(updateCategoryDto);
        }

        [HttpGet("Category/DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/Categories?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kategori silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("Category");

        }

        [HttpGet("Category/Articles/{id}")]
        public async Task<IActionResult> ArticlesByCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // Kategori adını göstermek için
            var catResponse = await client.GetAsync("http://localhost:5035/api/Categories");
            if (catResponse.IsSuccessStatusCode)
            {
                var catContent = await catResponse.Content.ReadAsStringAsync();
                var cats = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(catContent);
                ViewBag.CategoryName = cats?.FirstOrDefault(c => c.categoryId == id)?.categoryName;
            }

            var response = await client.GetAsync($"http://localhost:5035/api/Categories/ByCategory/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var articles = JsonConvert.DeserializeObject<List<ResultArticleDto>>(content);
                return View(articles);
            }
            return View(new List<ResultArticleDto>());
        }

          [HttpGet]
        public async Task<IActionResult> GetSomeCategories(int id)
        {var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5035/api/Categories?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kategori silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("Category");
            
        }

    }
}