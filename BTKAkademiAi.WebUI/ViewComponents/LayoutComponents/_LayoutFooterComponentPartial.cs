using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CategoryDtos;
using Newtonsoft.Json;

public class _LayoutFooterComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _LayoutFooterComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var client = _httpClientFactory.CreateClient();
            var responseMassage = await client.GetAsync("http://localhost:5035/api/Categories");
            if(responseMassage.IsSuccessStatusCode)
            {
                var jsonData = await responseMassage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
                //json -> data = deserialize 
                //data -> json -> serialize
                return View(values);
            }
            return View();
    }
}