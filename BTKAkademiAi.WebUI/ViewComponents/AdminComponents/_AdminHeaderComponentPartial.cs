using System.Security.Claims;
using BTKAkademiAi.WebUI.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BTKAkademiAi.WebUI.ViewComponents.AdminComponents
{
    public class _AdminHeaderComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _AdminHeaderComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Giriş yapmış kullanıcının Id'si (login sırasında claim olarak yazılır)
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return View(new ResultUserDto());
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5035/api/User/{userId}");

            if (!response.IsSuccessStatusCode)
            {
                return View(new ResultUserDto());
            }

            var content = await response.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<ResultUserDto>(content);

            return View(user ?? new ResultUserDto());
        }
    }
}