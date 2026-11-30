using System.Net.Http.Json;
using BTKAkademiAi.WebUI.Dtos.ContactDtos;
using Microsoft.AspNetCore.Mvc;

public class _ContactInfoComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _ContactInfoComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync("http://localhost:5035/api/Contacts/GetLastContact"); // kendi adresin

        ResultContactDto? contact = null;
        if (response.IsSuccessStatusCode)
        {
            contact = await response.Content.ReadFromJsonAsync<ResultContactDto>();
        }

        return View(contact);
    }
}