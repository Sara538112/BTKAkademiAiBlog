using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ContactDtos;
using Newtonsoft.Json;


namespace BTKAkademiAi.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutRightSideBarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _LayoutRightSideBarComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IViewComponentResult> InvokeAsync()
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
    }
}