using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;
using System.Net.Http.Headers;
using System.Text;


namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
   
   [Area("Admin")]
    public class CommentsController : Controller
    {
    private readonly IHttpClientFactory _httpClientFactory;
     private readonly IConfiguration _configuration;

        public CommentsController(IHttpClientFactory httpClientFactory ,  IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
             _configuration = configuration;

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

        [HttpGet]
        public IActionResult CreateComment(){
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(string commentDetail)
        {
            var client = new HttpClient();
            var apiKey = _configuration["HuggingFace:ApiKey"];
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var body = new
            {
                model = "meta-llama/Meta-Llama-3-8B-Instruct",
                messages = new[]
                {
                    new
                    {
                        role = "system", content = "You are a professional translator. Translate the Turkish text given by the user into English. Respond ONLY with the translation, without any explanation or extra text."
                    },
                    new
                    {
                        role = "user", content = commentDetail
                    }
                },
                max_tokens = 200,
                temperature = 0.1
            };

            var json = System.Text.Json.JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(
                "https://router.huggingface.co/v1/chat/completions",
                content);
            var responseString = await response.Content.ReadAsStringAsync();

            string englishText = commentDetail;

            if (response.IsSuccessStatusCode)
            {
                var result = System.Text.Json.JsonSerializer.Deserialize<ChatResponseDto>(responseString);
                englishText = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? commentDetail;
            }
            else
            {
                // Hata durumunda neyin yanlış gittiğini görmek için
                ViewBag.error = responseString;
            }

            ViewBag.v = englishText;
            return View();
        }
    }
}