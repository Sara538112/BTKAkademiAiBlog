using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ContactDtos;
using Newtonsoft.Json;


namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
     [Area("Admin")]
    public class AdminContactsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminContactsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> Contacts()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Contacts");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var contact = JsonConvert.DeserializeObject<List<ResultContactDto>>(content);
                return View(contact);
            }
            else
            {
                // Handle error response
                return View(new List<ResultContactDto>());
            }
        }

        [HttpGet]
        public IActionResult CreateContact()
        {
            return View(new CreateContactDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactDto createContactDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createContactDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5035/api/Contacts", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Contacts");
            }
              var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"API hatası ({(int)response.StatusCode}): {error}";
            return View(createContactDto);
        }

        [HttpGet]
        public IActionResult GetContact(int x)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateContact(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Contacts");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var contacts = JsonConvert.DeserializeObject<List<UpdateContactDto>>(content);
                var Contact = contacts?.Find(x => x.ContactId  == id);
                if (Contact != null)
                {
                    return View(Contact);
                }
            }
            return RedirectToAction("Contacts");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateContact(UpdateContactDto updateContactDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateContactDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5035/api/Contacts?id={updateContactDto.ContactId}", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Contacts");
            }
            return View(updateContactDto);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5035/api/Contacts?id={id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kategori silinemedi. Bağlı videolar olabilir.";
            }

            return RedirectToAction("Contacts");

        }
    }
}