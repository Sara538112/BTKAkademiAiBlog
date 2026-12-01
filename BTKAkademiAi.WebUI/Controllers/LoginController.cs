using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.RegisterDtos;
using BTKAkademiAi.WebUI.Dtos.LoginDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class LoginController : Controller
    {
         private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        [HttpGet]
        public IActionResult UserLogin()
        {
            return View();
        }

           [HttpPost]
        public async Task<IActionResult> UserLogin(UserLoginDto userLoginDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(userLoginDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/Login", stringContent);
            if (response.IsSuccessStatusCode)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userLoginDto.UserName)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Category", "Category");
            }

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı");
            return View(userLoginDto);
        }


    } 
}