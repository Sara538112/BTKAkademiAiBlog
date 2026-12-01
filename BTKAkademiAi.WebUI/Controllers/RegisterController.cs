using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.RegisterDtos;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class RegisterController : Controller
    {
         private readonly IHttpClientFactory _httpClientFactory;

        public RegisterController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        [HttpGet]
        public IActionResult UserRegister()
        {
            return View();
        }

           [HttpPost]
        public async Task<IActionResult> UserRegister(UserRegisterDto userRegisterDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(userRegisterDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/Registers", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("UserRegister" , "Login");
            }
            else 
            {
                return View();
            }
        }


    }
}