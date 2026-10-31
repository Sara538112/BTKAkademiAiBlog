using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.ArticleDtos;
using Newtonsoft.Json;

public class _DefaultCategoriesByLastestComponentPartial : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;

    public _DefaultCategoriesByLastestComponentPartial(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        
        var client = _httpClientFactory.CreateClient();
            var responseMassage = await client.GetAsync("http://localhost:5035/api/Blog/GetAllRecentArticles/");
            if(responseMassage.IsSuccessStatusCode)
            {
                var jsonData = await responseMassage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultArticleDto>>(jsonData);
                //json -> data = deserialize 
                //data -> json -> serialize
                return View(values);
            }
            return View();
    }
}