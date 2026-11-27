using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Models;
using BTKAkademiAi.WebUI.Dtos.UserDtos;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
    
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> UserList()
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

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View(new CreateUserDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createUserDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/User", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("UserList");
            }
              var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"API hatası ({(int)response.StatusCode}): {error}";
            return View(createUserDto);
        }

        [HttpGet]
        public IActionResult GetUser(int x)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUser(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/User");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var Users = JsonConvert.DeserializeObject<List<UpdateUserDto>>(content);
                var User = Users?.Find(x => x.Id == id);
                if (User != null)
                {
                    return View(User);
                }
            }
            return RedirectToAction("UserList");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updateUserDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateUserDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5035/api/User?id={updateUserDto.Id}", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("UserList");
            }
            return View(updateUserDto);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/User?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kategori silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("UserList");

        }
    }
}
