using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Models;
using BTKAkademiAi.WebUI.Dtos.UserDtos;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Controllers{
    
    public class WritersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WritersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> WritersList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/User");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<ResultUserDto>>(content);
                return View(users);
            }
            else
            {
                // Handle error response
                return View(new List<ResultUserDto>());
            }
        }
    }
}
