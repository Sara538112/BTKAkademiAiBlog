using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.SliderCarouselDtos;
using Newtonsoft.Json;


namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminSliderCarouselController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminSliderCarouselController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult>  SliderCarousel()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/SliderCarousel");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var sliderCarousel = JsonConvert.DeserializeObject<List<ResultSliderCarouselDto>>(content);
                return View(sliderCarousel);
            }
            else
            {
                // Handle error response
                return View(new List<ResultSliderCarouselDto>());
            }
        }

        [HttpGet]
        public IActionResult CreateSliderCarousel()
        {
            return View(new CreateSliderCarouselDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateSliderCarousel(CreateSliderCarouselDto createSliderCarouselDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createSliderCarouselDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/SliderCarousel", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("SliderCarousel");
            }
            return View(createSliderCarouselDto);
        }

        [HttpGet]
        public IActionResult GetSliderCarousel(int x)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSliderCarousel(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/SliderCarousel");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var sliderCarousel = JsonConvert.DeserializeObject<List<UpdateSliderCarouselDto>>(content);
                var SliderCarousel = sliderCarousel?.Find(x => x.SliderCarouselId  == id);
                if (SliderCarousel != null)
                {
                    return View(SliderCarousel);
                }
            }
            return RedirectToAction("SliderCarousel");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSliderCarousel(UpdateSliderCarouselDto updateSliderCarouselDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateSliderCarouselDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5035/api/SliderCarousel?id={updateSliderCarouselDto.SliderCarouselId}", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("SliderCarousel");
            }
            return View(updateSliderCarouselDto);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSliderCarousel(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/SliderCarousel?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kategori silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("SliderCarousel");

        }
    }
}