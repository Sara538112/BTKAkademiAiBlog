using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;
namespace BTKAkademiAi.WebUI.Controllers
{
    public class BlogController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public BlogController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> BlogList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMassage = await client.GetAsync("http://localhost:5035/api/Blog");
            if(responseMassage.IsSuccessStatusCode)
            {
                var jsonData = await responseMassage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultArticleDto>>(jsonData);
                //json -> data = deserialize 
                //data -> json -> serialize
                return View(values);
            }
            return View();
        }

        public async Task<IActionResult> BlogListByCategories(int id)
        {
           var client = _httpClientFactory.CreateClient();
            var responseMassage = await client.GetAsync("http://localhost:5035/api/Blog");
            if(responseMassage.IsSuccessStatusCode)
            {
                var jsonData = await responseMassage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultArticleDto>>(jsonData);
                //json -> data = deserialize 
                //data -> json -> serialize
                ViewBag.ArticleId = id;
                return View(values);
            }
            return View();
        }

    }
}