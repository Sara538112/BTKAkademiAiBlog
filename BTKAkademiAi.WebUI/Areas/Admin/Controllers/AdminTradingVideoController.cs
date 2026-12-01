
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BTKAkademiAi.WebUI.Models;
using BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto;
using BTKAkademiAi.WebUI.Dtos.UserDtos;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Newtonsoft.Json;
using System.Text;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TradingVideoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TradingVideoController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LIST
        public async Task<IActionResult> TradingVideoList()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "http://localhost:5035/api/TradingVideo");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var videos =
                    JsonConvert.DeserializeObject<List<ResultTradingVideoDto>>(content);

                return View(videos ?? new List<ResultTradingVideoDto>());
            }

            return View(new List<ResultTradingVideoDto>());
        }

        // CREATE GET
        [HttpGet]
        public async Task<IActionResult> CreateTradingVideo()
        {
            var client = _httpClientFactory.CreateClient();

            // Categories
            var categoryResponse = await client.GetAsync(
                "http://localhost:5035/api/Categories");

            if (categoryResponse.IsSuccessStatusCode)
            {
                var content = await categoryResponse.Content.ReadAsStringAsync();

                var categories =
                    JsonConvert.DeserializeObject<List<ResultCategoryDto>>(content);

                ViewBag.Categories = new SelectList(
                    categories,
                    "categoryId",
                    "categoryName");
            }

            // Users
            var userResponse = await client.GetAsync(
                "http://localhost:5035/api/User");

            if (userResponse.IsSuccessStatusCode)
            {
                var content = await userResponse.Content.ReadAsStringAsync();

                var users =
                    JsonConvert.DeserializeObject<List<ResultUserDto>>(content);

                ViewBag.Users = new SelectList(
                    users,
                    "Id",
                    "Name");
            }

            return View(new CreateTradingVideoDto());
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> CreateTradingVideo(
            CreateTradingVideoDto createTradingVideoDto)
        {
            var client = _httpClientFactory.CreateClient();

            createTradingVideoDto.CreatedDate = DateTime.Now;

            var jsonData = JsonConvert.SerializeObject(createTradingVideoDto);

            var stringContent = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "http://localhost:5035/api/TradingVideo",
                stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("TradingVideoList");
            }

            // Categories tekrar yükleniyor
            var categoryResponse = await client.GetAsync(
                "http://localhost:5035/api/Categories");

            if (categoryResponse.IsSuccessStatusCode)
            {
                var content = await categoryResponse.Content.ReadAsStringAsync();

                var categories =
                    JsonConvert.DeserializeObject<List<ResultCategoryDto>>(content);

                ViewBag.Categories = new SelectList(
                    categories,
                    "categoryId",
                    "categoryName",
                    createTradingVideoDto.CategoryId);
            }

            // Users tekrar yükleniyor
            var userResponse = await client.GetAsync(
                "http://localhost:5035/api/User");

            if (userResponse.IsSuccessStatusCode)
            {
                var content = await userResponse.Content.ReadAsStringAsync();

                var users =
                    JsonConvert.DeserializeObject<List<ResultUserDto>>(content);

                ViewBag.Users = new SelectList(
                    users,
                    "Id",
                    "Name",
                    createTradingVideoDto.AppUserId);
            }

            return View(createTradingVideoDto);
        }

        // UPDATE GET
        [HttpGet]
        public async Task<IActionResult> UpdateTradingVideo(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // İlgili videoyu getir
            var response = await client.GetAsync(
                $"http://localhost:5035/api/TradingVideo/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("TradingVideoList");
            }

            var content = await response.Content.ReadAsStringAsync();

            var tradingVideo =
                JsonConvert.DeserializeObject<UpdateTradingVideoDto>(content);

            if (tradingVideo == null)
            {
                return RedirectToAction("TradingVideoList");
            }

            // Categories
            var categoryResponse = await client.GetAsync(
                "http://localhost:5035/api/Categories");

            if (categoryResponse.IsSuccessStatusCode)
            {
                var categoryContent =
                    await categoryResponse.Content.ReadAsStringAsync();

                var categories =
                    JsonConvert.DeserializeObject<List<ResultCategoryDto>>(categoryContent);

                ViewBag.Categories = new SelectList(
                    categories,
                    "categoryId",
                    "categoryName",
                    tradingVideo.CategoryId);
            }

            // Users
            var userResponse = await client.GetAsync(
                "http://localhost:5035/api/User");

            if (userResponse.IsSuccessStatusCode)
            {
                var userContent =
                    await userResponse.Content.ReadAsStringAsync();

                var users =
                    JsonConvert.DeserializeObject<List<ResultUserDto>>(userContent);

                ViewBag.Users = new SelectList(
                    users,
                    "Id",
                    "Name",
                    tradingVideo.AppUserId);
            }

            return View(tradingVideo);
        }

        // UPDATE POST
        [HttpPost]
        public async Task<IActionResult> UpdateTradingVideo(
            UpdateTradingVideoDto updateTradingVideoDto)
        {
            var client = _httpClientFactory.CreateClient();

            var jsonData = JsonConvert.SerializeObject(updateTradingVideoDto);

            var stringContent = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync(
                $"http://localhost:5035/api/TradingVideo?id={updateTradingVideoDto.TradingVideoId}",
                stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("TradingVideoList");
            }

            // Categories tekrar yükleniyor
            var categoryResponse = await client.GetAsync(
                "http://localhost:5035/api/Categories");

            if (categoryResponse.IsSuccessStatusCode)
            {
                var content = await categoryResponse.Content.ReadAsStringAsync();

                var categories =
                    JsonConvert.DeserializeObject<List<ResultCategoryDto>>(content);

                ViewBag.Categories = new SelectList(
                    categories,
                    "categoryId",
                    "categoryName",
                    updateTradingVideoDto.CategoryId);
            }

            // Users tekrar yükleniyor
            var userResponse = await client.GetAsync(
                "http://localhost:5035/api/User");

            if (userResponse.IsSuccessStatusCode)
            {
                var content = await userResponse.Content.ReadAsStringAsync();

                var users =
                    JsonConvert.DeserializeObject<List<ResultUserDto>>(content);

                ViewBag.Users = new SelectList(
                    users,
                    "Id",
                    "Name",
                    updateTradingVideoDto.AppUserId);
            }

            return View(updateTradingVideoDto);
        }

        // DELETE
        [HttpGet]
        public async Task<IActionResult> DeleteTradingVideo(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.DeleteAsync(
                $"http://localhost:5035/api/TradingVideo?id={id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Trading video could not be deleted.";
            }

            return RedirectToAction("TradingVideoList");
        }
    }
}
