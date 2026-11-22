using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using BTKAkademiAi.WebUI.Dtos.TavilyDtos;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
    [Area("Admin")]
    public class AdminTavilyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminTavilyController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult index(){
            return View(new TavilySearchViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(TavilySearchViewModel model){

            if(string.IsNullOrWhiteSpace(model.Question)){
                model.Error ="Please write a Question.";
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer" ,_configuration["Tavily:ApiKey"] );

           var body = new
            {
                query = model.Question,
                topic = "general",
                search_depth = "advanced",
                country = "turkey",
                include_answer = true,
                max_results = 5
            };

            var json= JsonSerializer.Serialize(body);
            var content = new StringContent(json , Encoding.UTF8 , "application/json");

             try
            {
                var response = await client.PostAsync("https://api.tavily.com/search", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<TavilyResponseDto>(responseString);
                    model.Answer = result?.Answer;
                    
                     model.Sources = result?.Results
                        .Where(r => r.Score >= 0.7)
                        .OrderByDescending(r => r.Score)
                        .ToList() ?? new();
                }
                else
                {
                    model.Error = $"Tavily hatası ({(int)response.StatusCode}): {responseString}";
                }
            }
            catch (Exception ex)
            {
                model.Error = "İstek sırasında hata oluştu: " + ex.Message;
            }

            return View(model);
        }
    }
}